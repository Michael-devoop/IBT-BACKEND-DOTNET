# Day 63 Security Review and Exercise Evidence

This review is for the Day-63 Exercise AddisEats API in this repository. Evidence is based on the checked-in source and, where stated, an HTTP request to the local development instance. Do not treat source inspection as a substitute for the live checks recorded in later exercise sections.

## Exercise 1 — Six threat-model questions (before code changes)

### 1. What can I reach without a token?

**Routes:** `POST /api/v1/auth/login`; `GET /api/v1/restaurants`; `GET /api/v1/restaurants/{id}`; `GET /api/v1/restaurants/active`; `GET /api/v1/menu-items`; `GET /api/v1/menu-items/{id}`; `GET /restaurants/menu-items`; and the order routes `GET /api/v1/orders/{id}` and `POST /api/v1/orders`.

**Finding:** Login is explicitly `[AllowAnonymous]`, which is appropriate. Startup has a fallback policy requiring an authenticated user, so all matched endpoints require authentication unless explicitly marked anonymous. The two restaurant catalog reads, menu-item reads, and order reads therefore require a token even though their controllers do not declare `[Authorize]`. Order creation additionally requires the Customer role. The active-restaurants route declares `VerifiedCustomer`, but startup registers `VerifiedRestaurant` and mistakenly requires the Customer role there, so the policy reference is inconsistent. There is no registration endpoint in the pre-exercise source; therefore no registration request contract exists to test for role assignment yet.

**Risk/action:** Only login should be anonymous. Later exercises will record behavior after endpoint and request-contract changes; no authorization code has been changed for this first exercise.

### 2. What can I reach with the wrong token?

**Routes:** restaurant list/detail/active, menu-item list/detail/by-restaurant, and order read/create.

**Finding:** The fallback policy requires authentication for all matched endpoints. A valid wrong-role token can reach general catalog reads, since those routes have no role restrictions. Order creation has `[Authorize(Roles = "Customer")]`, so a valid non-Customer principal is rejected. Order read performs resource authorization using `OrderOwnerHandler`, which succeeds only for the matching customer ID. The active-restaurants policy name is inconsistent with startup configuration and has an incorrect role requirement, so that policy needs correction.

**Risk/action:** Add explicit authentication at controller level and make role/policy behavior consistent, then exercise wrong-role and owner cases as the API evolves.

### 3. What if I change the id?

**Routes:** `GET /api/v1/orders/{id}` is the object-ID route. `GET /api/v1/restaurants/{id}` and `GET /api/v1/menu-items/{id}` are also ID-based reads.

**Finding:** Order reads load the order and call `AuthorizeAsync(User, order, OrderOperations.Read)`; `OrderOwnerHandler` compares the caller's `NameIdentifier` to `Order.CustomerId`, which is the intended BOLA defense for customers. This is present in source but has not been live-verified against two authenticated customer accounts in Exercise 1. Restaurant and menu-item reads do not perform object-level ownership checks, but they are public catalog reads in this API rather than private customer resources. There is no order-cancel or order-update route.

**Risk/action:** Later live requests should compare an owner and non-owner token on the same existing order, and document 403 versus 404 behavior.

### 4. What if I send extra fields?

**Routes:** No register route exists. `POST /api/v1/orders` binds `CreateOrderDTO`, not the `Order` entity. The DTO declares `RestaurantId`, `MenuItemId`, `CustomerName`, `DeliveryAddress`, `CustomerPhone`, `Quantity`, and `TotalAmount`; it does not declare `totalEtb` or `customerId`.

**Finding:** ASP.NET Core's default JSON binding ignores unknown DTO properties, so `totalEtb` and `customerId` should not be bound. However, the declared `TotalAmount` is client-controlled and `OrderService.CreateOrder` copies it directly into the persisted in-memory order. This remains a price-tampering risk even though an extra property called `totalEtb` is ignored. The order model's `CustomerId` is not set by the service in the current code. A `role` field cannot be tested against a registration contract because registration is absent.

**Risk/action:** Exercise 2 will add a narrow registration request DTO that never accepts role. Exercise 3 will send both extra fields and record the actual response; server-calculated pricing and identity must remain server-controlled.

### 5. What if I send far too much?

**Routes/inputs:** `GET /api/v1/restaurants` accepts `RestaurantQuery.PageSize`; `GET /restaurants/menu-items` accepts a `pageSize` query parameter. Both are passed directly to LINQ `Take`. No request-body cap is configured in `Program.cs`. Existing collection-valued DTO properties were not found in the current DTO set; `PaginatedResultDTO<T>.Data` is a response collection, not a request collection.

**Finding:** Page size has no clamp or validation. Kestrel's default body limit is larger than the requested 2 MiB exercise limit, and the app has no explicit body-size setting. Rate limiting is not configured. A 10 MB request has not yet been sent in this initial audit.

**Risk/action:** Exercise 6 will enforce a 2 MiB body cap, cap any request DTO collections at 50, clamp or reject page sizes consistently, and record the observed 10 MB response. Exercise 8 will add endpoint-specific limits.

### 6. What does the error tell me?

**Routes:** Login returns a generic `Invalid phone number.` or `Invalid password.` message from `POST /api/v1/auth/login`; this reduces account enumeration. Order creation returns a `Problem` populated from the service result. The request DTO uses validation attributes, and `[ApiController]` should produce a 400 validation response for invalid model state.

**Finding:** No explicit exception-handling middleware or production error policy is configured in `Program.cs`. Swagger is development-only. The response behavior for an unhandled exception has not been probed. Login uses generic phone/password failure messages, although the phone error contains a typo (`phne`). The existing `OrderOwnerHandler` denies a non-owner, but the endpoint returns 404 before authorization when an order ID is absent, which can distinguish missing from inaccessible resources.

**Risk/action:** Check error responses during later live tests; production must not expose stack traces, database details, or distinguish account existence. Record only response evidence, not secrets or personal data.

## Existing controls acknowledged

- Order reads already contain an owner resource check (`OrderOwnerHandler`), though it needs live verification.
- Login uses a password hasher and JWT bearer tokens with configured issuer, audience, signature validation, and expiry (reviewed in `Program.cs` and `AuthService.cs`).
- Login gives generic failure messages.
- Catalog read endpoints use DTOs for restaurants; order creation binds a request DTO rather than the `Order` entity.
- Swagger is enabled only in Development.

## Exercise log

The remaining exercise sections will be appended after each exercise, with request/response evidence and local verification status. Secrets and bearer tokens must not be recorded here.

## Exercise 2 — Registration role over-posting

**Before:** The source exposed only `POST /api/v1/auth/login`; `POST /api/v1/auth/register` had no mapped action. A live before-response could not be captured because the baseline application stopped before the valid HTTP probe completed. No unsupported status is claimed here.

**After:** Added `RegisterRequestDTO`, whose allow-listed fields are `fullName`, `phone`, and `password`; `role` is not a request property. The service explicitly assigns `Role = "Customer"` and `IsVerified = false`. The action response contains public profile fields only, never the password hash. Duplicate phone numbers return 409. A request containing `"role":"Restaurant"` is expected to create only a Customer account (201); this after-response is pending live verification.

## Exercise 3 — Order price and identity over-posting

**Before:** The pre-exercise `CreateOrderDTO` did not declare `totalEtb` or `customerId`, so default JSON binding ignored those unknown fields. It did declare `TotalAmount`, and `OrderService` copied that client value directly, so a client could choose the price through the accepted `totalAmount` property. `CustomerId` was not populated from the token in the service. Baseline live order response was not captured because the earlier local test process was shut down before a reliable authenticated request was made.

**After:** `CreateOrderDTO` accepts restaurant ID, delivery address, and up to 50 item/quantity entries only. `totalEtb` and `customerId` are unknown DTO fields and are ignored; there is no client-supplied total field. The order service receives customer ID, name, and phone from the authenticated principal, loads each menu item's price server-side, verifies the items belong to the selected restaurant, and computes the total. The `.http` request demonstrates the extra fields. Build succeeded after Exercises 2-3; the final response is pending live end-to-end verification.

## Exercise 4 — CORS and frontend origin

**Change:** CORS origins now come from `Cors:AllowedOrigins`. `appsettings.json` contains only the production site origin `https://addiseats.et`; `appsettings.Development.json` separately permits the Module 3 development origin `http://localhost:3000`. CORS is limited to GET/POST/PATCH/DELETE/OPTIONS and Authorization/Content-Type headers. `UseCors` remains before authentication, so browser preflight can be answered without a bearer token. Production-only HSTS was also enabled; HSTS is intentionally disabled in Development to avoid pinning localhost.

**Compatibility evidence:** Repository-wide search found no Module 3 frontend project or source files, so an actual frontend browser flow cannot be verified from this workspace. The origin matches the existing CORS origin previously used by the API (`http://localhost:3000`). A direct preflight check against the running Development API is pending final integration verification. Production origin must be replaced with the deployed site origin via configuration when the real deployment host is known.

## Exercise 5 — Security headers

**Change:** Added middleware setting `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`, and `Content-Security-Policy: default-src 'none'`. Kestrel's `AddServerHeader` is disabled and the middleware removes `Server` as a second safeguard.

**Verification:** Browser Network-tab screenshot is pending final application startup and browser verification. No screenshot is claimed until captured.

## Exercise 6 — Resource limits

**Change:** Kestrel's maximum request body is set to 2 MiB. The only request DTO collection (`CreateOrderDTO.Items`) has `[MaxLength(50)]` and the response pagination collection has `[MaxLength(100)]`. Restaurant paging validates positive page numbers and page sizes from 1-100; menu paging clamps page to at least 1 and page size to 1-100.

**Verification:** The 10 MB request and observed response code are pending a final live request. Invalid restaurant paging should return 400; oversized bodies should be rejected by Kestrel, normally as 413 (actual response recorded after test).

## Exercise 7 — JWT signing secret

**Change:** Added a project `UserSecretsId`, stored `Jwt:SigningKey` using `dotnet user-secrets set`, and removed the signing key from `appsettings.json`. No secret value is recorded here. Production must supply the equivalent `Jwt__SigningKey` environment variable from its secret manager.

**Verification:** `dotnet build AddisEats.Api.csproj --no-restore` succeeded after the change. Static inspection confirms `appsettings.json` contains issuer, audience, and token lifetime but no signing key. Application startup with Development user secrets is to be confirmed in the final live verification pass.

## Exercise 8 — Endpoint rate limits

**Change:** Added fixed-window limits of five requests per minute for auth registration/login (partitioned by remote IP) and ten requests per minute for order routes (partitioned by JWT subject, falling back to remote IP when unauthenticated). Rejections return HTTP 429 and a `Retry-After` header in seconds.

**Verification:** Repeated auth/order requests and actual Retry-After values are pending a final live verification pass.

## Day 64 — File uploads

- Added `IFileStorage` and `LocalFileStorage`; files are written under `days/Day-64/Exercise/uploads`, outside the API project, with path containment checks. The directory is ignored by the repository `.gitignore`.
- Menu photo upload is restricted to the restaurant role and checked against the menu item's restaurant owner. It accepts a multipart part named `file`, caps the request at 5 MiB, checks measured size, allow-listed extension, declared MIME type, and JPEG/PNG/WebP signature bytes, then rewinds before saving under a generated GUID name. The original basename is recorded for display only.
- Replacing a menu or confirmation photo removes the previous stored file. Menu photo reads return `Cache-Control: public, max-age=604800`. Confirmation photos can be uploaded by the assigned courier and read only by a user authorized to read the parent order; reads return `Cache-Control: private, no-store`.
- Live hostile test: text bytes uploaded as `text.jpg` with declared `image/jpeg` returned HTTP 400, code `FILE_SIGNATURE_INVALID`.
- Generated a tiny local JPEG fixture for verification. Menu upload returned 201 with a Location header; three successive uploads left one file. Public menu-photo read returned 200 with `Cache-Control: public, max-age=604800`.
- Courier confirmation upload returned 201 with a Location header; authorized read returned 200, `Cache-Control: private, no-store`, and image bytes.
- `dotnet build AddisEats.Api.csproj` succeeded. The API started in Development and the hostile multipart request was exercised at `http://localhost:5159`.
