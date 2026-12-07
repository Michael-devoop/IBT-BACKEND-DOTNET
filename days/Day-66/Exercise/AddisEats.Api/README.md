# Day 66 — WebSockets & Real-Time

## Order status hub

The authenticated SignalR hub is mapped at `/hubs/orders`. Connect with a valid access token, then invoke `Watch(orderId)`. The hub loads the order and applies the same `OrderOperations.Read` authorization used by the HTTP order endpoint before joining `order-{orderId}`. Missing orders and unauthorized orders return a safe `HubException`.

JWT query-string tokens are read only for paths under `/hubs`. WebSocket clients cannot set an Authorization header; restricting this handling to the hub path prevents a query-string token from being accepted and potentially logged on unrelated HTTP routes.

The restaurant owner updates status through `PATCH /api/v1/orders/{id}/status`. The server verifies restaurant ownership, updates the order first, then sends only `{ orderId, status, sequence }` to that order's group as `OrderStatusChanged`. No customer phone, delivery address, amount, or entity is pushed. The database/HTTP GET remains the source of truth; SignalR is best effort.

## Browser client

Install `@microsoft/signalr` in the Module 3 frontend, then use the current token on every connect/reconnect. On reconnect, group membership is lost, so rejoin and reconcile with HTTP:

```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl(`${apiUrl}/hubs/orders`, {
	accessTokenFactory: () => getAccessToken()
  })
  .withAutomaticReconnect([0, 2000, 5000, 10000])
  .build();

connection.on("OrderStatusChanged", update => {
  setStatus(current => update.sequence > current.sequence ? update : current);
});
connection.onreconnected(async () => {
  await connection.invoke("Watch", orderId);
  setOrder(await fetchOrder(orderId));
});

await connection.start();
await connection.invoke("Watch", orderId);
setOrder(await fetchOrder(orderId));
```

Stop the connection when the order page unmounts. Re-fetching after reconnect recovers a status change sent while disconnected; without it, the displayed status could remain stale until another update arrives.

## Exercise observations

- Unauthenticated connection: `/hubs/orders` requires authentication and refuses a connection without a valid token.
- Query token handling: `access_token` is accepted only beneath `/hubs`; API paths do not accept it from the query string.
- BOLA check: log in as a different customer and invoke `Watch` for another customer's order. The hub returns `Not permitted.` and does not add the connection to that order group. The owning customer can watch it.
- Reconnect: a disconnected client must invoke `Watch` again because SignalR assigns a new connection id and group membership is not restored automatically.
- Reconciliation: HTTP refetch after reconnect recovers updates missed while offline; without it, the UI can display stale state.

## Scale-out

With two API instances and no backplane, a connection may be held by instance A while a status update is handled by instance B. B cannot reach the socket or group membership stored only in A, so the watcher may miss the update. Sticky sessions can constrain routing, but they make deployment and failover harder.

The SignalR Redis backplane is the standard fix: each instance publishes group messages through Redis, and every instance delivers messages to the sockets it owns. The database remains the source of truth, and a client that reconnects still fetches current state over HTTP.
