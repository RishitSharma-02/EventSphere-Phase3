# Phase 2: Core Backend and Business Logic

I approve the reported Phase 1 verification results for continued development.

The Phase 1 implementation has been verified in your execution environment. Native Windows verification on my laptop is still pending because Windows blocked the downloaded dotnet-tools.json file during EF tool restoration. Do not mark native Windows execution as verified.

Continue developing the existing EventHub project. Do not rebuild the application from scratch.

Follow the original Wipro Capstone PPT, the approved 23-point Master Prompt, and the Mandatory Accuracy and Verification Protocol.

Implement ONLY Phase 2.

## 1. Inspect Existing Implementation

Before modifying any code:

- Inspect the existing Phase 1 codebase.
- Read all persistent project tracking documents.
- Review the existing architecture, entities, migrations, authentication, authorization, and tests.
- Preserve all working Phase 1 functionality.
- Preserve compatible dependency versions and lockfiles.
- Establish a baseline by running existing builds and tests.
- Resolve genuine foundation issues before introducing dependent features.

Do not unnecessarily rewrite working authentication or database architecture.

## 2. Event Category Management

Implement:

- Create categories.
- Update categories.
- List categories.
- Delete or deactivate eligible categories.
- Prevent duplicate category names.
- Prevent invalid deletion of categories associated with events.
- Enforce appropriate Super Admin permissions.

## 3. Event Management

Implement complete event management APIs with:

- Create event.
- Edit event.
- Delete eligible draft event.
- Publish event.
- Cancel event.
- Complete event.
- Retrieve event details.
- List published events.
- List organiser-owned events.
- Search, filtering, sorting, and pagination.
- Event category assignment.
- Online and offline event support.
- Registration deadline.
- Capacity management.

Implement the event lifecycle:

Draft → Published → Completed

Published events may also transition to Cancelled.

Validate all status transitions.

Enforce:

- Valid event dates.
- Positive event capacity.
- Valid registration deadlines.
- Organiser ownership.
- Appropriate role permissions.
- Preservation of booking history.
- Prevention of registration for invalid events.
- Protection of sensitive online meeting information.

## 4. Booking Management

Implement complete booking APIs for:

- Registering for an event.
- Cancelling a booking.
- Viewing personal booking history.
- Viewing booking details.
- Viewing event participant lists.
- Viewing booking status.
- Managing bookings for organiser-owned events.

Use appropriate booking statuses:

- Confirmed.
- Waitlisted.
- Cancelled.

Implement actual database-backed functionality.

## 5. Capacity Control and Duplicate Prevention

This is the most important business logic of Phase 2.

Implement:

- Automatic seat availability calculation.
- Application-level duplicate booking prevention.
- Database-level duplicate booking protection.
- Reliable capacity enforcement.
- Transactional booking operations.
- Safe cancellation operations.
- Concurrent booking protection.
- Safe handling of repeated requests.

When multiple participants attempt to register for the last available seat simultaneously, confirmed registrations must never exceed event capacity.

Use SQL Server transactions, appropriate database constraints, and a concurrency-control strategy suitable for the existing EF Core architecture.

Do not rely exclusively on frontend validation or simple count-before-insert logic.

Document how concurrency is handled and why the implementation is safe.

## 6. Waitlist Management

Implement:

- Automatic waitlist placement when an event becomes full.
- FIFO waitlist ordering with deterministic tie-breaking.
- Waitlist cancellation.
- Automatic promotion when a confirmed booking is cancelled and registration remains open.
- Appropriate booking notifications.
- Prevention of duplicate active waitlist entries.

Ensure waitlist promotion and capacity updates occur safely within the appropriate transactional boundary.

Handle edge cases involving cancelled events, expired registration deadlines, concurrent cancellations, and repeated requests.

## 7. Attendance Management

Allow authorized organisers to:

- View confirmed participants.
- Mark attendance.
- Update attendance records.
- View attendance summaries.
- Generate attendance reports.

Track attendance separately from booking status.

Enforce event ownership and appropriate attendance eligibility rules.

## 8. User Administration and Account Management

Complete remaining backend functionality for:

- Viewing and searching users.
- Creating organiser accounts.
- Managing user roles.
- Activating and deactivating accounts.
- Updating user profiles.
- Password reset using secure expiring tokens.
- Basic application configuration.

Prevent unauthorized role changes and privilege escalation.

Ensure account deactivation is enforced for protected operations, including requests using previously issued JWTs.

If external email configuration is unavailable, implement and document a secure development-only password reset testing mechanism.

Never expose password reset tokens through public production endpoints or logs.

## 9. Notification System

Implement persistent database-backed in-app notifications for:

- Booking confirmation.
- Waitlist registration.
- Waitlist promotion.
- Booking cancellation.
- Event cancellation.
- Upcoming event reminders.

Implement APIs to:

- Retrieve notifications.
- Retrieve unread notification counts.
- Mark notifications as read.
- Mark all notifications as read.

Use a reliable, simple scheduling approach for event reminders.

Prevent duplicate reminders.

Do not introduce unnecessary external infrastructure.

Do not claim email delivery has occurred unless an actual email provider is configured and delivery is verified.

## 10. Reports and Dashboard APIs

Implement actual backend APIs for all three user roles.

### Super Admin

- Total users.
- Total organisers.
- Total participants.
- Total events.
- Upcoming events.
- Published events.
- Registration statistics.
- Booking trends.
- Category distribution.
- Recent activity.
- System-wide reports.

### Event Organiser

- Total owned events.
- Upcoming events.
- Confirmed bookings.
- Available seats.
- Waitlisted participants.
- Capacity utilization.
- Attendance statistics.
- Recent registrations.

### Participant

- Upcoming booked events.
- Confirmed bookings.
- Waitlisted bookings.
- Cancelled bookings.
- Recent notifications.

Implement relevant CSV exports for registration and attendance reports.

All statistics must be calculated from actual database records.

Do not use hardcoded values, random statistics, mock API responses, or fake analytics.

## 11. API Quality and Security

Maintain the existing Clean Architecture.

Ensure:

- Thin controllers.
- Business logic in application services and appropriate domain components.
- Appropriate repository and Unit of Work abstractions.
- Asynchronous database operations.
- DTO-based API contracts.
- Consistent validation.
- Standardized Problem Details responses.
- Meaningful HTTP status codes.
- Server-side role authorization.
- Resource ownership validation.
- Safe pagination limits.
- Centralized exception handling.
- Swagger/OpenAPI documentation.

Preserve clear naming conventions and beginner-understandable code.

Do not introduce microservices, Redis, Kafka, CQRS frameworks, or unnecessary architectural complexity.

## 12. Database Updates

Update the database schema wherever required.

- Preserve existing migration history.
- Generate new EF Core migrations for schema changes.
- Do not delete or reset existing databases unnecessarily.
- Configure appropriate foreign keys, unique constraints, and indexes.
- Preserve existing user accounts and data during upgrades.
- Validate migrations against SQL Server.

Provide clearly documented database upgrade instructions for existing Phase 1 installations.

## 13. Mandatory Automated Testing

Preserve the existing 30 Phase 1 tests and verify that they continue to pass.

Add meaningful tests covering:

- Event creation and validation.
- Event lifecycle transitions.
- Invalid event capacity.
- Invalid event dates.
- Organiser ownership enforcement.
- Successful event booking.
- Duplicate booking prevention.
- Booking a full event.
- Waitlist ordering.
- Automatic waitlist promotion.
- Booking cancellation.
- Concurrent requests for the final available seat.
- Concurrent cancellations and promotions.
- Capacity reduction validation.
- Booking cancelled or expired events.
- Unauthorized resource access.
- Role-based authorization.
- Account deactivation.
- Password reset.
- Attendance management.
- Notification generation.
- Dashboard data accuracy.

Use actual relational database integration tests for transaction, constraint, and concurrency behavior.

Critical SQL Server-specific behavior must be verified against SQL Server, not exclusively against an in-memory database.

Do not weaken existing tests merely to make the build pass.

## 14. Frontend Scope Restriction

Preserve the existing Phase 1 React frontend and authentication flows.

Do not build the complete professional frontend, role-based dashboards, or final UI design during Phase 2.

Those belong to Phase 3.

You may make minimal frontend modifications required to preserve compatibility with updated authentication or API contracts.

Use Swagger, automated integration tests, and API requests to verify Phase 2 functionality.

Document the request and response contracts needed for Phase 3 frontend integration.

## 15. Execution-Based Verification

After implementation:

1. Restore dependencies.
2. Build the backend in Release configuration.
3. Run all existing and new automated tests.
4. Apply new database migrations.
5. Verify migration repeatability.
6. Test all newly implemented API groups.
7. Verify authentication and authorization.
8. Verify concurrent booking behavior using SQL Server.
9. Verify waitlist promotion and cancellation.
10. Build the existing React frontend.
11. Fix discovered errors.
12. Repeat failed checks.
13. Extract the final deliverable into a clean directory and verify that it can be built using the documented setup process.

Record actual commands and results.

If an operation cannot be verified, explicitly mark it as NOT VERIFIED or BLOCKED.

Never fabricate test results.

## 16. Windows Compatibility

Preserve and improve the existing Windows setup scripts.

Account for:

- Installed .NET 10 SDK.
- Node.js 22.14.0.
- npm 11.3.0.
- SQL Server 2022 Express LocalDB.
- Default MSSQLLocalDB instance.
- Windows PowerShell.
- VS Code.
- Downloaded ZIP files carrying Windows Mark of the Web.

Document the safe process for unblocking the trusted dotnet-tools.json file and other necessary trusted project files.

Do not disable Windows security globally.

Provide clear upgrade instructions for users who already have Phase 1 installed.

Do not claim native Windows compatibility has been verified unless actual Windows execution was performed.

## 17. Documentation Updates

Update:

- docs/REQUIREMENTS.md
- docs/IMPLEMENTATION_PLAN.md
- docs/PROJECT_STATUS.md
- docs/TECHNICAL_DECISIONS.md
- docs/VERIFICATION_REPORT.md
- README.md

Also document:

- Event lifecycle.
- Booking architecture.
- Transaction and concurrency strategy.
- Waitlist workflow.
- Database changes.
- REST API contracts.
- Security decisions.
- Remaining Phase 3 and Phase 4 requirements.

Maintain the requirements traceability checklist.

Distinguish original Wipro requirements from additional engineering decisions.

## 18. Phase 2 Acceptance Criteria

Phase 2 should be considered verified only when:

- Phase 1 functionality remains operational.
- All existing tests continue to pass.
- Event management APIs work.
- Organiser ownership is enforced.
- Duplicate bookings are prevented.
- Overbooking is prevented.
- Booking cancellation works.
- Waitlist ordering and promotion work.
- Attendance management works.
- Notifications are persistent and functional.
- User administration and account management work.
- Reports return actual database-driven statistics.
- Database migrations execute successfully.
- Backend and frontend builds succeed.
- API contracts are documented.
- No critical security or data consistency defects remain.

Clearly report any acceptance criteria that could not be verified.

## 19. Final Deliverables

Provide:

1. Complete updated EventHub project ZIP.
2. Phase 2 verification report.
3. Actual backend and frontend build results.
4. Actual automated test results.
5. Database migration results.
6. Concurrent booking test evidence.
7. Updated API documentation.
8. Updated requirements traceability checklist.
9. Windows setup and upgrade instructions.
10. Known issues and environment limitations.
11. Phase 3 readiness assessment.

Name the downloadable files:

- EventHub-Phase2.zip
- EventHub-Phase2-Verification.md

Do not publish to GitHub, provision Azure resources, or create paid services without my explicit approval.

Start implementing Phase 2 now.

Prioritize functional completeness, reliability, security, and maintainability. Avoid unnecessary complexity.

Stop after completing the Phase 2 implementation and verification report.

Do not begin Phase 3 until I approve Phase 2.