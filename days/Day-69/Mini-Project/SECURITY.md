# Day 63 Mini-Project Security Review

This review is scoped to the Day-63 Mini-Project AddisEats API. The six answers describe the baseline examined before this security pass; implementation and live results follow. Do not record bearer tokens or secret values in this file.

## Six threat-model questions

### 1. What can I reach without a token?

`POST /api/v1/auth/login` is explicitly `[AllowAnonymous]`, which is appropriate. `AuthController` has `[Authorize]` at class level, and the business controllers for restaurants, menu items, and orders also require authorization at class level. Therefore the other mapped routes require an authenticated principal. There is no registration action in this API. Startup sets a fallback policy requiring authentication as an additional default. The `GET /api/v1/restaurants/active` route and order creation apply stricter verified-user policy attributes.

### 2. What can I reach with the wrong token?

General restaurant and menu-item reads allow any authenticated role. The active-restaurants route requires `VerifiedCustomer`; creating an order requires the Customer role and `VerifiedCustomer`. Restaurant activation and menu-item update require the Restaurant role and then authorize the loaded resource against its owner. A Courier or Customer token cannot perform those Restaurant-only mutations. Order cancellation/read are checked by `OrderOwnerHandler`: customers can read/cancel their own orders, restaurants can cancel orders placed at their restaurant, and assigned couriers can read orders. The checks are present in code; cross-account response codes are pending final live verification.

### 3. What if I change the id?

`GET /api/v1/orders/{id}` loads the order, then calls `AuthorizeAsync` with `OrderOperations.Read`; `OrderOwnerHandler` checks customer ownership or courier assignment. `DELETE /api/v1/orders/{id}` similarly checks `OrderOperations.Cancel` for the owning customer or restaurant. `PUT /api/v1/menu-items/{id}` and `PUT /api/v1/restaurants/{id}/active` check the resource owner. These resource authorization handlers are already present. The controllers return 404 for a missing object before authorization, while an existing unauthorized object returns 403; this reveals existence. The live cross-account outcomes will be recorded after the pass.

### 4. What if I send extra fields?

Before the security pass, `POST /api/v1/orders` bound a DTO that accepted customer name, phone, and total amount from the client. The order service copied the client amount and details into the order, making these declared DTO fields a real tampering risk; `customerId` and `role` were not fields on that DTO. `PUT /api/v1/menu-items/{id}` previously accepted price through its update DTO. There is no registration endpoint. The current allow-listed order DTO accepts only restaurant ID, delivery address, and menu-item IDs/quantities; customer identity is taken from JWT claims and totals are calculated from server menu data. Menu updates accept only name and description. No request-body DTO binds role, customer ID, paid flag, or money total.

### 5. What if I send far too much?

Before the pass, Kestrel's request-body limit was not explicitly configured, page sizes flowed to LINQ `Take` without a maximum, and authentication and order routes had no rate limits. The current API caps request bodies at 2 MiB, order item lists at 50, catalog collections at 100, and page sizes at 100; page-size validation rejects out-of-range restaurant requests and menu paging clamps values. Auth and order requests use endpoint-specific fixed-window limits and return `Retry-After` when rejected.

### 6. What does the error tell me?

Before the pass, login used different text for an unknown phone and a wrong password, and order errors returned service-provided messages/codes. The order resource lookup returns 404 before authorization, while an existing unauthorized order returns 403, revealing existence. Timing logs included request paths. The current API returns the same generic login failure for unknown phone and bad password, uses generic validation, order, and exception responses, and logs controller name/status/duration/correlation ID without URL, query, token, or personal data. Missing versus unauthorized object responses still differ as noted above; no stack trace or database detail is returned.

## Controls already present before this pass

- Authenticated fallback policy, class-level authorization on business controllers, and explicit anonymous login.
- JWT issuer, audience, signature, and lifetime validation, plus a short token lifetime.
- Password hashes for demo accounts.
- Order read/cancel ownership and restaurant/menu ownership handlers.
- Dedicated request DTOs for order creation and menu-item update.
- Swagger enabled only in Development.

## Implementation and verification log

The signing key was found in the repository's existing commit history. It was removed from tracked settings and rotated to a new random value held in Mini-Project user secrets. Removing a committed value from the current file alone does not erase it from history.

## Transport, CORS, headers, and request bounds

- CORS origins come from `Cors:AllowedOrigins`; tracked production settings contain the named production origin, while Development configuration contains the localhost frontend origin. Allowed methods and headers are explicit.
- HSTS is enabled only outside Development.
- Security middleware sets `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, and `Content-Security-Policy: default-src 'none'`. Kestrel's Server header is disabled and response middleware removes `Server`.
- Kestrel request bodies are capped at 2 MiB. Order request lists are limited to 50 entries; page sizes reject values outside 1–100. Catalog list responses are capped at 100.

## Abuse limits and secret handling

- `POST /api/v1/auth/login` is limited to five requests per minute per remote IP. `api/v1/orders` is limited to ten requests per minute per authenticated subject, falling back to remote IP when no subject is available. Rejections are HTTP 429 with `Retry-After` seconds.
- The old signing key was found in the repository's history and has been rotated to a new random key held in Mini-Project user secrets. `appsettings.json` no longer contains a signing key. A historical secret remains present in earlier commits; full removal requires a coordinated history rewrite and push, which is not performed in this workspace session.
- Seed account passwords are read from user secrets (`DemoUsers:CustomerPassword`, `DemoUsers:RestaurantPassword`, `DemoUsers:CourierPassword`) and are required at startup; source no longer contains seed password literals. The checked-in `authorization.http` contains placeholders for all account phones and passwords; set local IDE environment variables before use.

## Live verification results

Verified against the Development API at `http://localhost:5158` using local user secrets. The auth and order limit checks share in-memory rate-limiter state with earlier requests in that run.

- Hostile order body containing `customerId`, `customerName`, `customerPhone`, `totalEtb`, `totalAmount`, `isPaid`, and `role`: HTTP 201. The returned order JSON contains only `id`, `restaurantId`, `menuItemId`, and `courierId`; identity and price came from the authenticated user and menu data.
- 10 MiB login body: HTTP 413 with `The request body exceeds the allowed size.`; no stack trace or internals.
- Restaurant `pageSize=1000000`: HTTP 400 with a generic validation response. Authenticated `GET /api/v1/menu-items` returns at most 100; by-restaurant menu paging clamps to 1–100.
- CORS preflight from configured `http://localhost:3000`: HTTP 204 with that exact allowed origin, explicit methods, and `Authorization,Content-Type` headers. No wildcard origin.
- Unauthorized catalog response: `X-Content-Type-Options=nosniff`, `X-Frame-Options=DENY`, `Referrer-Policy=no-referrer`, and `Content-Security-Policy=default-src 'none'`; `Server` absent.
- Auth requests reached HTTP 429 with `Retry-After: 60`. Order reads reached HTTP 429 with `Retry-After: 60` at the configured per-subject threshold.
- Incorrect login credentials return the same generic message for unknown phone and bad password. Invalid-model and order error responses use generic text. Request timing logs use controller name/status/duration/correlation ID, not request paths, query strings, tokens, customer data, or address details.
- Build: `dotnet build AddisEats.Api.csproj` succeeded. Existing unrelated nullable/documentation warnings remain.

Historical-secret caveat: the former signing key (and prior demo credential strings) remain in earlier Git commits. The active values have been rotated and source config no longer contains them, but this workspace has not rewritten history or pushed. Do not publish this repository until the existing repository owner has coordinated history removal and credential rotation.
