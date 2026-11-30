# Addis Eats API authorization matrix

The API uses JWT bearer authentication. Login is the only anonymous endpoint. All other API controllers require an authenticated user. `VerifiedCustomer` requires both the `Customer` role and the exact `verified=true` claim; `VerifiedRestaurant` requires the `Restaurant` role and the same claim. Order and menu/restaurant mutation endpoints perform resource authorization after loading the resource, returning 404 when it does not exist and 403 when it exists but is not owned/assigned to the caller.

## Demo accounts

| Account | Phone | Password | Role | Verified |
| --- | --- | --- | --- | --- |
| Michael Abebe | `0912345678` | `Addis@123` | Customer | yes |
| Customer 2 | `0912345610` | `Addis@123` | Customer | yes |
| Customer 3 | `0912345679` | `Addis@123` | Customer | yes |
| Bole Restaurant | `0923456789` | `Restaurant@123` | Restaurant | yes |
| Dawit Courier | `0934567890` | `Courier@123` | Courier | yes |
| Lucy Restaurant | `0945678901` | `Restaurant@123` | Restaurant | yes |

Use the `/api/v1/auth/login` endpoint to get a token, then supply it as `Authorization: Bearer <token>`. Restaurant 4 owns restaurants 1-2; Restaurant 6 owns restaurant 3 and the remaining seeded restaurants. Courier 5 is assigned to orders 1-2. The API is an in-memory demo; successful cancellation removes the order for the lifetime of the process.

## Authorization matrix

| Endpoint | Anonymous | Customer | Restaurant owner | Other restaurant | Assigned courier | Unassigned courier |
| --- | --- | --- | --- | --- | --- | --- |
| `POST /api/v1/auth/login` | 200 / 401 | 200 / 401 | 200 / 401 | 200 / 401 | 200 / 401 | 200 / 401 |
| `GET /api/v1/restaurants`, `GET /api/v1/restaurants/{id}` | 401 | 200 | 200 | 200 | 200 | 200 |
| `GET /api/v1/menu-items`, `GET /api/v1/menu-items/{id}`, `GET /restaurants/menu-items` | 401 | 200 | 200 | 200 | 200 | 200 |
| `GET /api/v1/restaurants/active` | 401 | 200 if verified; otherwise 403 | 403 | 403 | 403 | 403 |
| `POST /api/v1/orders` | 401 | 201 if verified; otherwise 403 | 403 | 403 | 403 | 403 |
| `GET /api/v1/orders/{id}` | 401 | 200 only for own order; else 403 | 403 | 403 | 200 only for assigned order; else 403 | 403 |
| `DELETE /api/v1/orders/{id}` | 401 | 204 only for own order; else 403 | 204 only for an order at own restaurant; else 403 | 403 | 403 | 403 |
| `PUT /api/v1/menu-items/{id}` | 401 | 403 | 204 only for an item at own restaurant; else 403 | 403 | 403 | 403 |
| `PUT /api/v1/restaurants/{id}/active?isActive=true` | 401 | 403 | 204 only for own restaurant if verified; else 403 | 403 | 403 | 403 |

A valid token with the wrong role is 403. Missing/invalid/expired bearer authentication is 401. For resource operations, a missing resource is 404; an existing resource that is not owned or assigned is 403. No current signup endpoint is exposed; new accounts would require a verified admin workflow before receiving `verified=true`.
