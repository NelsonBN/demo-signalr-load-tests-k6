import { check, sleep } from 'k6';
import http from 'k6/http';
import ws from 'k6/ws';

const API_HOST = __ENV.API_HOST || 'http://localhost:8080';
const DURATION = parseInt(__ENV.DURATION || '1000');
const WS_HOST = API_HOST.replace(/^http/, 'ws');

// SignalR frames are delimited by ASCII record separator (0x1e)
const RS = String.fromCharCode(30);

export default () => {
  console.log(`[SETUP] API_HOST=${API_HOST}, WS_HOST=${WS_HOST}, DURATION=${DURATION}`);

  // --- SignalR WebSocket test ---
  const negotiateRes = http.post(`${API_HOST}/demo-hub/negotiate?negotiateVersion=1`);
  console.log(`[HTTP][POST: /negotiate] ${negotiateRes.status} ${negotiateRes.status_text} body=${negotiateRes.body}`);
  check(negotiateRes, { 'negotiate: status 200': (r) => r.status === 200 });

  const { connectionId, connectionToken } = JSON.parse(negotiateRes.body);

  let handshakeOk = false;
  let messagesReceived = 0;

  const wsRes = ws.connect(
    `${WS_HOST}/demo-hub?id=${encodeURIComponent(connectionToken)}`,
    null,
    (socket) => {
      socket.on('open', () => {
        socket.send(`{"protocol":"json","version":1}${RS}`);
      });

      socket.on('message', (data) => {
        // Loop through all frames in the message (there may be multiple frames in a single message)
        for (const frame of data.split(RS).filter(Boolean)) {
          const msg = JSON.parse(frame); // parse the frame as JSON
          console.log(`[WS] ${JSON.stringify(msg)}`);
          if (Object.keys(msg).length === 0) {
            // handshake ack — trigger the demo stream targeted at this connection
            handshakeOk = true;
            const streamRes = http.get(`${API_HOST}/demo?duration=${DURATION}&connectionId=${connectionId}`);
            console.log(`[HTTP][GET: /demo (stream trigger)] ${streamRes.status} ${streamRes.status_text} body=${streamRes.body}`);
          } else if (msg.type === 1) {
            messagesReceived++;
          }
        }
      });

      socket.setTimeout(() => socket.close(), 2000);
    }
  );

  check(wsRes, { 'ws: upgraded (101)': (r) => r && r.status === 101 });
  check({ handshakeOk, messagesReceived }, {
    'ws: handshake completed': (r) => r.handshakeOk,
    'ws: received streamed messages': (r) => r.messagesReceived > 0,
  });

  sleep(1);
}
