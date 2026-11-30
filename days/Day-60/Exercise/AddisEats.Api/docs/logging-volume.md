# Logging Level and Volume Check

Configured `AddisEats.Api` at `Debug`, and `Microsoft` plus `Microsoft.EntityFrameworkCore` at `Warning` in `appsettings.json`.

For one local `GET /api/v1/restaurants` request returning `200 OK`, the baseline emitted five application-owned request records: four ad-hoc console messages and one request-timing record. After the change, it emitted two application-owned records: one structured Debug start record and one structured Information completion record. That is three fewer records, a 60% decrease for the sampled request. The Microsoft HTTPS-redirection warning appeared in both samples and is excluded from that application-owned count.

This is a one-request sample, not a long-term traffic measurement.
