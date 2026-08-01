import { check, sleep } from 'k6';
import http from 'k6/http';
import ws from 'k6/ws';

const API_HOST = __ENV.API_HOST || 'http://localhost:8090';
const DURATION = parseInt(__ENV.DURATION || '1000');
const WS_HOST = API_HOST.replace(/^http/, 'ws');

export default () => {
  console.log(`[SETUP] API_HOST=${API_HOST}, WS_HOST=${WS_HOST}, DURATION=${DURATION}`);

  // --- Native WebSocket test (no negotiate/handshake, connect directly) ---
  let connectionId;
  let messagesReceived = 0;

  const wsRes = ws.connect(`${WS_HOST}/demo-ws`, null, (socket) => {
    socket.on('message', (data) => {
      const parts = data.split("|");
      console.log(`[WS] ${data}`);
      if(parts.length == 2) {
        // welcome message — carries the connectionId used to target this socket
        connectionId = parts[1];
        const streamRes = http.get(`${API_HOST}/demo?duration=${DURATION}&connectionId=${connectionId}`);
        console.log(`[HTTP][GET: /demo (stream trigger)] ${streamRes.status} ${streamRes.status_text} body=${streamRes.body}`);
      } else {
        messagesReceived++;
      }
    });

    socket.setTimeout(() => socket.close(), 2000);
  });

  check(wsRes, { 'ws: upgraded (101)': (r) => r && r.status === 101 });
  check({ connectionId, messagesReceived }, {
    'ws: welcome received': (r) => !!r.connectionId,
    'ws: received streamed messages': (r) => r.messagesReceived > 0,
  });

  sleep(1);
}
