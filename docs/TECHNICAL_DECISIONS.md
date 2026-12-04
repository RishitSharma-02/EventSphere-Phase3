# Technical decisions and assumptions

| Decision | Reason, source and consequence |
|---|---|
| One .NET 10 modular monolith | Master §§2,10. Four projects compile as Domain ← Application ← Infrastructure, with the API composing Application and Infrastructure. Identity types live in Infrastructure to keep Domain independent of the framework. |
| SQL Server 2022 Express, compatibility 160 | Local verification used Microsoft SQL Server. Windows LocalDB is the preferred student setup. The EF Core 10 SQL Server provider supports SQL Server 2019 onwards. |
| EF Core DbContext and DbSet | The context tracks changes and commits units of work. An explicit transaction spans Identity account and role creation. Phase 2 adds the focused event repository and transaction boundary described below. |
| Exact dependencies and tracked locks | .NET SDK 10.0.404, runtime and direct Identity/EF/JWT packages 10.0.15, local EF CLI 10.0.15. NuGet restore with locked mode and npm ci validate the transitive graphs. See the verification report for other versions. |
| Short-lived in-memory bearer token | The master permits a bearer client. The SPA keeps its token in React memory for 15 minutes. Refresh/new tabs require sign-in. No cookie or web storage contains the token. The API verifies signature, algorithm, issuer, audience, lifetime, active account, security stamp digest and current roles. |
| Logout scope | Logout rotates the Identity security stamp, immediately revoking every JWT issued for that account. The UI explicitly labels this action. Rechecking account and roles costs database reads per authenticated request. |
| Role-specific entry checks | The three account pages have matching server authorization checks. Their 204 response confirms entry. Phase 2 enforces Super Admin permissions on the corresponding business APIs. Public registration accepts only display name, email and password. |
| Identity and SQL constraints | Identity hashes passwords and enforces strength, unique email and five-attempt lockout. Unique normalized email and user name capture concurrent signups. Account creation plus Participant assignment succeed or roll back together. |
| Repeatable, explicit initialization | EF applies migrations explicitly. The separate initializer creates role definitions in a transaction. Optional seed accounts require Development and supplied credentials. It never upgrades an existing account on an email match. Secrets stay outside the project. |
| Foundation schema assumptions | Registration may close at the event start. Cancelled bookings remain in history and a participant may register again. Attendance is separate from booking status. The event and booking tables have SQL Server rowversion columns. Seat allocation, waitlist FIFO and lifecycle business rules wait for Phase 2. |
| Authentication phase boundary | PPT slides 6 and 11 distinguish the full user-management module from basic Phase 1 auth. Password reset, profile editing and administrative user/role management remain open full-project requirements. Deactivation enforcement is present; a deactivation-management UI is future work. |
| UI and notifications | The UI supports sign-in, registration and accounts. The business APIs are available in Phase 2. Dashboard, notification and event screens belong to Phase 3. |
| Local networking | The API binds to loopback using the development launch profile. Vite proxies requests to that API. Production mode requires HTTPS, disables Swagger UI, and applies no cross-origin allowlist unless explicitly configured. Deployment and proxy settings require a later hosting review. |
| Governance | The PPT suggests CI in Phase 3; master §21 schedules CI/CD work in Phase 4. Record this sequencing difference. Both sources require CI for final submission. The phase authorization governs current work. |

## Phase 2 additions

| Decision | Reason and boundary |
|---|---|
| Focused event repository and transaction boundary | IEventLedger exposes booking queries and runs each mutation under one SQL transaction. EventWorkflow and BookingWorkflow hold lifecycle and allocation policy. Read-only reports query EF directly. |
| Event key lock and filtered indexes | Serialize writes for the same event before reading capacity. Keep cancelled history. Save notifications with the booking. A keyed retry identifies its historical request even after cancellation. |
| Attendance eligibility and meeting privacy | Only confirmed participants count for attendance, and marking opens when the event starts. Catalogue lists omit meeting URLs. See CORE_BACKEND.md for detail access. |
| Single database scheduler | Minute polls and a unique booking reminder key support retry and restart. No external queue or scheduled cloud job required. |
| Account recovery | Identity's Data Protection token provider, 20-minute expiry, Development-only private mailbox and optional TLS SMTP. Production delivery has no live provider evidence. |
| Reporting | SQL aggregates include real records. The 30-day trend window, recent limits and upcoming-event capacity denominator are documented in CORE_BACKEND.md. |
| Database upgrade | Preserve InitialFoundation and the existing secret-store identifier. Add settings and nullable indexed keys. No new package dependencies. |
| Phase gate | Phase 3 will provide the business UI, subject to approval. Windows LocalDB and external SMTP remain independent checks. |

[Booking and notification rules](CORE_BACKEND.md) · [SQL Server table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table) · [Microsoft Identity recovery](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/accconfirm?view=aspnetcore-10.0)

## Request flow and project dependencies

```mermaid
flowchart TD
    UI["React account pages"] -->|HTTP| API["ASP.NET Core API"]
    API -->|contracts| App["Application"]
    API -->|registers services| Infra["Infrastructure"]
    Infra -->|implements contracts| App
    App --> Domain["Domain"]
    Infra -->|Identity and EF Core| SQL["SQL Server"]
```

On registration, the API validates the request, Identity hashes the password, and one database transaction creates the user and the Participant membership. At login, the API returns a signed access token and its expiry. The SPA checks the account using that token. Subsequent protected requests validate the signature and expiry, then check the stored account and roles before applying the endpoint's authorization rule.

## Official references

- Microsoft .NET support and SDK downloads. [Support policy](https://dotnet.microsoft.com/platform/support/policy/dotnet-core) · [SDK downloads](https://dotnet.microsoft.com/download/dotnet/10.0)
- Provider support, migration commands and authentication behavior. [SQL Server provider](https://learn.microsoft.com/ef/core/providers/sql-server/) · [EF migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying) · [JWT bearer validation](https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)
- NuGet package identities, dependency constraints and frameworks. [EF SQL Server](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer/10.0.15) · [Identity](https://www.nuget.org/packages/Microsoft.AspNetCore.Identity.EntityFrameworkCore/10.0.15) · [JWT](https://www.nuget.org/packages/Microsoft.AspNetCore.Authentication.JwtBearer/10.0.15) · [Swagger](https://www.nuget.org/packages/Swashbuckle.AspNetCore/9.0.6)
- Frontend runtime and package metadata. [Vite guide](https://vite.dev/guide/) · [Vite manifest](https://registry.npmjs.org/vite/8.4.0) · [React DOM manifest](https://registry.npmjs.org/react-dom/19.3.1) · [Router manifest](https://registry.npmjs.org/react-router-dom/7.18.7) · [React plugin manifest](https://registry.npmjs.org/@vitejs%2fplugin-react/6.3.0)
