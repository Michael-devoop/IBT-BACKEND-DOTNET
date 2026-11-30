# Log Privacy Review

## Scope and limitation

Reviewed the Day-60 API logging statements and one locally generated request. No retained one-hour log export was available, so this is a source-level review rather than a claim that a full hour of historical logs was inspected.

## Personal or sensitive values identified

- The configured contact phone number was written to standard output during startup. Removed that output.
- `CreateOrderDTO.DeliveryAddress` was included in order log messages. Removed it from the log templates.
- `CustomerName` and `CustomerPhone` are personal data in the order request, but were not found in the logging statements reviewed.
- The correlation ID is not an authentication credential, but can link a request across log entries. It remains scoped for troubleshooting and should not be treated as a secret or used for authorization.

## Current logging fields

Order logs contain only restaurant and order identifiers. Request timing logs contain the HTTP method, path, status code, and elapsed time. The request path excludes the query string, so query-string values are not copied into these timing logs.
