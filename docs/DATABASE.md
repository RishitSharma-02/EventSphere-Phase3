# Database foundation

SQL Server is the system of record. Schema creation uses the migration and model snapshot in `src/EventHub.Infrastructure/Migrations`. The initializer runs after migration. No public API writes event, booking, category or notification data in Phase 1.

```mermaid
erDiagram
    AspNetUsers ||--o{ AspNetUserRoles : has
    AspNetRoles ||--o{ AspNetUserRoles : grants
    AspNetUsers ||--o{ Events : organises
    Categories ||--o{ Events : classifies
    Events ||--o{ Bookings : receives
    AspNetUsers ||--o{ Bookings : makes
    AspNetUsers ||--o{ Notifications : receives
    Events o|--o{ Notifications : concerns
```

Identity also supplies role claims, user claims, logins and tokens. The UserRoles pair is a composite primary key. Users have normalized unique email and user name, a display name, creation time and active flag. Passwords are processed through ASP.NET Core Identity.

| Table | Important constraints |
|---|---|
| Categories | Unique name, up to 100 characters |
| Events | Required organiser and category; positive capacity; end after start; registration deadline at or before start; valid status/type; rowversion; status and date index |
| Bookings | Required event and participant; one active row per event/participant via unique filtered index; checked status, attendance and cancellation timestamp; event/status/time/ID index; rowversion |
| Notifications | Required recipient; optional event; bounded kind and message; nullable read timestamp; recipient/read/time index |
| Foreign keys | Domain relationships restrict deletion to preserve history; Identity keeps its standard internal relationship behavior. |

Stored numbers are stable schema values. Event status 0/1/2/3 means Draft/Published/Completed/Cancelled. Booking status 0/1/2 means Confirmed/Waitlisted/Cancelled. Attendance 0/1/2 means Unmarked/Present/Absent. These numbers must be preserved or migrated deliberately.

## Migration commands from the solution folder

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet tool restore
dotnet build EventHub.sln -c Release
dotnet ef migrations has-pending-model-changes --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build
dotnet ef migrations script --idempotent --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build --output InitialFoundation.sql
dotnet ef database update --project src/EventHub.Infrastructure --startup-project src/EventHub.API --configuration Release --no-build
dotnet run --project src/EventHub.API -c Release --no-build --no-launch-profile -- --initialize
```

The scripts expect local configuration from setup or the environment. Schema history and repeated registration behavior are exercised in the SQL Server test suite. Guaranteeing last-seat allocation across transactions is a later booking requirement.

## Phase 2 upgrade

The additive CoreOperations migration adds Settings with one row (ID 1, reminder lead time 24 hours), nullable Bookings.RequestId and nullable Notifications.ReminderBookingId. A filtered unique index on event, participant and non-null request key prevents replay duplication. A second filtered unique index and a restricted booking foreign key enforce one reminder per booking. Existing rows retain their IDs, status and history. The original active booking constraint and FIFO index continue to apply. The original migration is delivered unchanged. [Upgrade procedure](WINDOWS-UPGRADE.md) · [SQL migration verification](VERIFICATION_REPORT.md)
