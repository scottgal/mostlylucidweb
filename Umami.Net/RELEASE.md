# Umami.Net 1.2.0

- Adds a native .NET 11 build and retains .NET 8, 9 and 10.
- Adds `TryTrackServerEvent` for queued events without visitor request metadata.
- Detects filtered collector responses even when the HTTP status is 200. The background worker continues after a request timeout.
- Reports missing core analytics fields as BadGateway and supports both legacy and current active visitor counts.
- Updates Microsoft.Extensions, IdentityModel, Polly and NodaTime.

The integration suite exercises 52 cases per target against each of Umami 3.4.0 and 3.5.1 with PostgreSQL.

[Upgrade guide](https://github.com/scottgal/mostlylucidweb/blob/umamiv1.2.0/Umami.Net/MIGRATION.md)
