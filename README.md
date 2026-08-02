# Demo - SignalR without native client

## Demos

* [k6 Script - SignalR](./tests/Test.SignalR.js) - k6 script to load test the SignalR hub.
* [http files - SignalR](./tests/Test.SignalR.http) - HTTP requests to test the hub manually.
* [Web Page Demo - SignalR](./tests/Test.SignalR.html) - A simple web page to test the hub manually.
* [k6 Script - Native WebSockets](./tests/Test.NativeWebsockets.js) - k6 script to load test the native WebSocket endpoint.
* [http files - Native WebSockets](./tests/Test.NativeWebsockets.http) - HTTP requests to test the native WebSocket endpoint manually.
* [Web Page Demo - Native WebSockets](./tests/Test.NativeWebsockets.html) - A simple web page to test the native WebSocket endpoint manually.


## SignalR WebSocket basics

This demo uses SignalR over WebSocket. The connection has three phases:

1. `negotiate`, where the client asks SignalR for a temporary `connectionToken`.
2. `WebSocket`, where the client reconnects with that token
3. `handshake`, where the client sends a JSON payload to tell SignalR which protocol it will use.

**Examples:**

1. Call `/demo-hub/negotiate` to get a `connectionToken`.
2. Open a WebSocket connection to `/demo-hub?id=<connectionToken>`.
3. Send the SignalR handshake as the first message.

In other words, the WebSocket URL is not enough by itself. SignalR expects the first payload to say which protocol the client will use and where the message ends.

## SignalR handshake

The first message sent over the socket must be this JSON payload followed by the Record Separator character (`\u001e`):

```text
{"protocol":"json","version":1}\u001e
```

This means:

- `protocol`: the message format used by the client. In this sample it is `json`.
- `version`: the handshake protocol version. For the current SignalR JSON protocol, this is usually `1`.
- `\u001e`: the delimiter that tells SignalR the message ended.

Without the final `\u001e`, SignalR receives text but cannot know where the first message stops, so the hub does not complete the handshake.


## Same message as hex

The exact same handshake can be written as bytes in hexadecimal:

```text
7b 22 70 72 6f 74 6f 63 6f 6c 22 3a 22 6a 73 6f 6e 22 2c 22 76 65 72 73 69 6f 6e 22 3a 31 7d 1e
```

This is the same message, byte by byte:

- `7b` = `{`
- `22` = `"`
- `70 72 6f 74 6f 63 6f 6c` = `protocol`
- `3a` = `:`
- `6a 73 6f 6e` = `json`
- `2c` = `,`
- `76 65 72 73 69 6f 6e` = `version`
- `31` = `1`
- `7d` = `}`
- `1e` = Record Separator

Use the plaintext version when typing the request manually. Use the hex version when you want to see the raw bytes that SignalR expects at the transport level.


## Postman Example

Use Postman to test the flow manually:

1. Send a `POST` request to `http://localhost:8080/demo-hub/negotiate?negotiateVersion=1`.
2. Copy the `connectionToken` from the response.
3. Open a new `WebSocket Request` in Postman with this URL:

```text
ws://localhost:8080/demo-hub?id={{connectionToken}}
```

4. As soon as the socket connects, send the SignalR handshake as the first message:

```text
{"protocol":"json","version":1}\u001e
```

5. After the handshake succeeds, the server can send the welcome message from `OnConnectedAsync`.

Example sequence:

```text
POST http://localhost:8080/demo-hub/negotiate?negotiateVersion=1

WebSocket ws://localhost:8080/demo-hub?id={{connectionToken}}
send: {"protocol":"json","version":1}\u001e
```

Notes:

- `http` files are useful for HTTP requests, but WebSocket testing is easier in Postman or another WebSocket client.
- The handshake message must end with the Record Separator character (`\u001e`).
- If you see a 404 on the WebSocket request, the token may be stale, or the socket was opened too late after `negotiate`.


## Native WebSockets (Demo.NativeWebsockets)

This demo (`Demo.NativeWebsockets`, port `8090`) exposes a plain ASP.NET Core WebSocket endpoint instead
of a SignalR hub, so there is no `negotiate` step and no handshake/framing protocol to speak first.

1. Connect directly to `ws://localhost:8090/demo-ws`.
2. The server immediately sends a welcome message as a single JSON WebSocket frame, e.g.:

```json
{"content":"Welcome to the Demo WebSocket!","generatedAt":"2026-01-01T00:00:00Z","connectionId":"..."}
```

3. Use the `connectionId` from that welcome message to target this connection specifically, or omit it
   to broadcast to every connected client:

```text
GET http://localhost:8090/demo?duration=1000&connectionId=<connectionId>
GET http://localhost:8090/demo?duration=1000
```

Each streamed message is a standalone JSON WebSocket text frame (no delimiter needed), e.g.
`{"content":"Message 1","generatedAt":"2026-01-01T00:00:00Z"}`.


## Setup k6

https://grafana.com/docs/k6/latest/set-up/install-k6/


## Command line examples

```bash
k6 run -e API_HOST=http://localhost:8080 --vus 20 --duration 10s Test.SignalR.js
k6 run -e API_HOST=http://localhost:8080 --vus 1 --iterations 1 Test.SignalR.js
k6 run -e API_HOST=http://localhost:8080 -e DURATION=1000 --vus 1 --iterations 1 Test.SignalR.js
```

```bash
k6 run -e API_HOST=http://localhost:8090 --vus 20 --duration 10s Test.NativeWebsockets.js
k6 run -e API_HOST=http://localhost:8090 --vus 1 --iterations 1 Test.NativeWebsockets.js
k6 run -e API_HOST=http://localhost:8090 -e DURATION=1000 --vus 1 --iterations 1 Test.NativeWebsockets.js
```
