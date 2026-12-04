# Role

Act as a Senior Full-Stack .NET Developer, Software Architect, UI/UX Designer, Database Engineer, QA Engineer, and DevOps Engineer with experience building professional enterprise applications.

Build a complete, functional, production-oriented Event Management System for my Wipro COE .NET Full Stack Individual Capstone Project.

My submission deadline is within two days. Prioritize reliability, functional completeness, maintainability, security, and successful deployment over unnecessary complexity.

I have limited experience with C#, .NET, and React. Therefore, the code must be professionally structured but understandable to a junior developer.

Do not just provide a development plan, sample code, mockup, or incomplete prototype. Implement the actual working application and all required supporting files.

# 1. Project Information

**Project Name:** EventHub

**Project Type:** Enterprise Event Management System

**Client:** XYZ Events Pvt Ltd

XYZ Events Pvt Ltd organizes technical conferences, workshops, webinars, hackathons, cultural events, and internal training programs.

Currently, the company manages registrations using Excel sheets, emails, and Microsoft Teams, resulting in:

- Duplicate registrations.
- Improper seat and capacity management.
- Lack of secure authentication.
- Lack of role-based authorization.
- Difficulty managing participants.
- Manual booking and cancellation processes.
- Difficulty generating reports.
- Lack of centralized data management.

Build a secure, centralized, full-stack application that solves these problems.

Use the attached Wipro Capstone presentation as the primary source of requirements. Do not omit functional or technical requirements specified in the presentation.

# 2. Mandatory Technology Stack

## Frontend

- React.js using JavaScript.
- Vite.
- HTML5.
- CSS3.
- Bootstrap 5 with custom CSS.
- React Router.
- Fetch API or Axios for backend communication.
- Lucide icons.
- Recharts for dashboard visualizations where appropriate.

Do not use TypeScript.

## Backend

- C#.
- ASP.NET Core Web API.
- .NET 10 LTS, unless the training environment requires another supported version.
- Entity Framework Core.
- ASP.NET Core Identity.
- JWT authentication.
- Role-based authorization.
- Dependency injection.
- LINQ.
- RESTful APIs.
- OpenAPI/Swagger documentation.

Use compatible, stable package versions and verify their compatibility before implementation.

## Database

- Microsoft SQL Server for local development.
- Azure SQL Database for cloud deployment.
- Entity Framework Core Code First.
- Database migrations.
- Foreign key relationships.
- Appropriate constraints and indexes.

## Testing and DevOps

- xUnit.
- Git and GitHub.
- GitHub Actions.
- Azure App Service.
- Environment-based configuration.

Do not replace the .NET backend with Node.js, Firebase, Supabase, or another backend technology.

# 3. UI/UX Design Requirements

Design the application as a polished, professional enterprise SaaS product developed by an experienced product engineering team.

The interface must not look like a generic AI-generated website or a basic college project.

## Visual Design

Use the following design direction:

- Clean, modern, corporate appearance.
- Professional navy blue, slate, white, and neutral gray color palette.
- Inter or a similar professional sans-serif font.
- Consistent typography hierarchy.
- Proper alignment and spacing.
- Subtle borders and shadows.
- Restrained use of rounded corners.
- Well-designed forms and data tables.
- Responsive layouts for desktop, tablet, and mobile.
- Accessible color contrast.
- Consistent buttons, inputs, dropdowns, modals, and status indicators.

Avoid:

- Excessive gradients.
- Glassmorphism.
- Neon colors.
- Unnecessary animations.
- Oversized headings.
- Excessive rounded cards.
- Decorative elements without purpose.
- Generic AI-generated marketing text.
- Unnecessary emojis.
- Cluttered dashboards.

## Application Layout

Implement reusable layout components including:

- Collapsible sidebar.
- Top navigation bar.
- User profile dropdown.
- Notification panel.
- Breadcrumb navigation.
- Responsive mobile navigation.
- Page headers.
- Confirmation dialogs.
- Toast notifications.
- Loading states.
- Empty states.
- Error states.
- Pagination controls.

Use a consistent design system throughout the application.

## Dashboard Design

Design role-specific dashboards containing relevant information, meaningful statistics, recent activities, event summaries, and real database-driven charts.

Never display hardcoded statistics or fake analytics as actual system data.

# 4. User Roles and Permissions

Implement three distinct roles:

1. Super Admin.
2. Event Organiser.
3. Participant.

Enforce authorization on the backend for every protected operation. Hiding frontend buttons alone is not sufficient security.

## Super Admin

Implement:

- Secure login.
- System overview dashboard.
- View and search all users.
- Create and manage organiser accounts.
- Assign and manage user roles.
- Activate or deactivate user accounts.
- View all events.
- View all bookings.
- Manage event categories.
- View system-wide reports.
- Manage basic application settings.
- Monitor event and registration statistics.
- Export relevant reports as CSV.

Super Admin should have appropriate system-level access.

## Event Organiser

Implement:

- Organiser dashboard.
- Create new events.
- Edit existing events.
- Delete eligible draft events.
- Publish events.
- Cancel events.
- Manage event categories through existing category selections.
- Manage event capacity.
- View registered participants.
- View waitlisted participants.
- Search and filter participant lists.
- Manage participant bookings for owned events.
- Mark participant attendance.
- View event-specific analytics.
- Export participant and attendance reports as CSV.

An organiser must not be able to modify another organiser's events unless explicitly authorized.

## Participant

Implement:

- Account registration.
- Secure login.
- Password reset.
- Profile management.
- Browse published events.
- Search and filter events.
- View event details.
- Register for events.
- Cancel bookings.
- Join waitlists.
- View booking history.
- View booking status.
- Receive booking confirmations, cancellation notifications, and event reminders.

Public registration must always assign the Participant role. Users must not be able to assign themselves privileged roles.

# 5. Authentication and Security

Implement secure authentication using ASP.NET Core Identity and JWT.

Requirements:

- Registration.
- Login.
- Logout.
- Password hashing using ASP.NET Core Identity.
- Secure password validation.
- Unique email addresses.
- JWT expiration.
- JWT signature, issuer, and audience validation.
- Role-based authorization.
- Protected API endpoints.
- Protected frontend routes.
- Password reset using secure, expiring tokens.
- Profile update.
- Proper handling of expired or invalid tokens.
- Account deactivation enforcement.
- Login rate limiting or account lockout protection.
- Input validation.
- Protection against SQL injection.
- Protection against unauthorized resource access.
- Proper CORS configuration.
- Centralized exception handling.
- Safe frontend rendering to prevent XSS.
- HTTPS in production.

Prefer secure HTTP-only cookies for token storage where appropriate. If cookie-based authentication is used, implement appropriate CSRF protections.

Never store passwords in plaintext.

Never hardcode JWT signing keys, database credentials, administrator passwords, deployment credentials, or other secrets in the source code.

Prevent privilege escalation and insecure direct object references.

# 6. Event Management Module

Each event should contain appropriate fields such as:

- Event ID.
- Event title.
- Description.
- Category.
- Organiser.
- Event type: Online or Offline.
- Location or online meeting information.
- Start date and time.
- End date and time.
- Registration deadline.
- Maximum capacity.
- Event status.
- Created timestamp.
- Updated timestamp.

Implement a clear event lifecycle:

Draft → Published → Completed

Published events may also transition to Cancelled.

Support appropriate validation for each status transition.

Rules:

- Only authorized organisers and admins can manage events.
- Participants can only browse eligible published events.
- Event capacity must be greater than zero.
- Registration deadline must be valid.
- End time must be later than start time.
- Past, completed, unpublished, and cancelled events cannot accept new bookings.
- Capacity cannot be reduced below the number of confirmed bookings.
- Events with booking history should not be permanently deleted in a way that destroys historical records.
- Sensitive online meeting details should only be accessible to authorized users.

# 7. Booking Management and Capacity Control

This is a critical module. Implement it carefully with reliable database-backed business logic.

Implement:

- Event registration.
- Booking confirmation.
- Booking cancellation.
- Booking history.
- Booking status.
- Automatic capacity validation.
- Waitlist management.
- Participant attendance tracking.

Use appropriate booking statuses such as:

- Confirmed.
- Waitlisted.
- Cancelled.

Attendance should be tracked separately from booking status.

## Mandatory Business Rules

- A participant cannot have multiple active registrations for the same event.
- Prevent duplicate registrations at both application and database levels.
- Confirmed bookings must never exceed event capacity.
- If an event becomes full, allow the participant to join the waitlist.
- Waitlist ordering should follow FIFO.
- When a confirmed booking is cancelled, automatically promote the next eligible waitlisted participant if registration is still allowed.
- Prevent booking of invalid or cancelled events.
- Only authorized users can cancel or modify bookings.
- Handle repeated booking and cancellation requests safely.
- Preserve booking and cancellation history.
- Prevent race conditions when multiple participants attempt to book the last available seat simultaneously.

Use appropriate SQL Server transactions, database constraints, and concurrency control to guarantee data consistency.

Do not rely only on frontend seat counters or a simple capacity check before inserting a booking.

# 8. Notifications

Implement persistent, database-backed in-app notifications for:

- Successful booking.
- Waitlist registration.
- Waitlist promotion.
- Booking cancellation.
- Event cancellation.
- Upcoming event reminders.

Implement read and unread notification states.

Use a reliable background process or documented scheduling approach for reminders.

External email integration may be optional if credentials or an email service are unavailable. Do not simulate successful email delivery.

For password recovery, implement a secure development testing mechanism and document how to configure a real email provider for production.

# 9. Reports and Analytics

## Admin Dashboard

Display real data for:

- Total users.
- Total organisers.
- Total participants.
- Total events.
- Published events.
- Upcoming events.
- Total registrations.
- Booking trends.
- Event category distribution.
- Recent activity.

## Organiser Dashboard

Display:

- Total owned events.
- Upcoming events.
- Total confirmed bookings.
- Available seats.
- Waitlisted participants.
- Capacity utilization.
- Attendance statistics.
- Recent registrations.

## Participant Dashboard

Display:

- Upcoming booked events.
- Confirmed bookings.
- Waitlisted bookings.
- Cancelled bookings.
- Recent notifications.

Implement appropriate search, filtering, sorting, pagination, and CSV exports.

All statistics must be generated from actual backend data.

# 10. Backend Architecture

Follow pragmatic Clean Architecture with separation of concerns.

Use a modular monolithic architecture. Do not introduce microservices or unnecessary design patterns.

Organize the backend approximately as follows:

```text
EventHub/
├── src/
│   ├── EventHub.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   └── Constants/
│   │
│   ├── EventHub.Application/
│   │   ├── DTOs/
│   │   ├── Interfaces/
│   │   ├── Services/
│   │   ├── Validators/
│   │   ├── Mappings/
│   │   └── Common/
│   │
│   ├── EventHub.Infrastructure/
│   │   ├── Data/
│   │   ├── Configurations/
│   │   ├── Repositories/
│   │   ├── Identity/
│   │   ├── Authentication/
│   │   ├── Notifications/
│   │   └── Migrations/
│   │
│   └── EventHub.API/
│       ├── Controllers/
│       ├── Middleware/
│       ├── Extensions/
│       ├── Configuration/
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
├── tests/
│   ├── EventHub.UnitTests/
│   └── EventHub.IntegrationTests/
├── docs/
├── scripts/
├── .github/
│   └── workflows/
├── .gitignore
├── EventHub.sln
└── README.md
```

Architecture requirements:

- Domain contains core business entities and rules.
- Application contains business services, DTOs, and abstractions.
- Infrastructure contains persistence, authentication implementation, and external integrations.
- API contains controllers, middleware, and configuration.
- Controllers must remain thin.
- Business logic must reside in application services or appropriate domain components.
- Implement repository and Unit of Work abstractions where they provide clear value and align with the Wipro requirements.
- Avoid unnecessary wrappers around every EF Core method.
- Use dependency injection.
- Use asynchronous database operations.
- Use DTOs instead of exposing database entities directly.
- Use consistent validation and API error responses.
- Use meaningful naming conventions.
- Avoid circular project dependencies.
- Avoid over-engineering.

# 11. Frontend Architecture

Use a maintainable feature-oriented folder structure:

```text
frontend/
├── public/
├── src/
│   ├── assets/
│   ├── components/
│   │   ├── common/
│   │   ├── forms/
│   │   ├── tables/
│   │   └── charts/
│   ├── layouts/
│   ├── pages/
│   │   ├── auth/
│   │   ├── public/
│   │   ├── admin/
│   │   ├── organiser/
│   │   └── participant/
│   ├── features/
│   │   ├── events/
│   │   ├── bookings/
│   │   ├── users/
│   │   └── notifications/
│   ├── services/
│   ├── context/
│   ├── hooks/
│   ├── routes/
│   ├── utils/
│   ├── styles/
│   ├── App.jsx
│   └── main.jsx
├── package.json
├── package-lock.json
└── vite.config.js
```

Frontend requirements:

- Reusable React components.
- Centralized API configuration.
- Authentication context.
- Role-based protected routes.
- Proper form validation.
- Consistent error handling.
- Separation of UI and API communication.
- Loading and disabled states during submissions.
- Prevention of accidental duplicate submissions.
- Responsive design.
- No unnecessary dependencies.
- Avoid oversized components containing unrelated functionality.

All frontend buttons, forms, filters, menus, and actions must work correctly.

# 12. Database Design

Design a normalized relational database.

Include appropriate entities for:

- Users.
- Roles.
- UserRoles.
- Events.
- Categories.
- Bookings.
- Notifications.
- Application settings where necessary.

Use ASP.NET Core Identity's existing authentication and role tables instead of implementing insecure custom password storage.

Implement:

- Primary keys.
- Foreign keys.
- Unique constraints.
- Database-level duplicate booking protection.
- Appropriate indexes.
- Audit timestamps.
- Concurrency handling.
- EF Core entity configurations.
- Migrations.
- Safe and repeatable database initialization.

Generate an ER diagram and document table relationships.

Provide optional development seed data for demonstration, including example events, categories, and role-specific accounts.

Clearly distinguish sample development data from production data.

Do not enable insecure default credentials in production.

# 13. REST API Design

Implement consistent, well-organized REST APIs.

Example endpoint groups:

```text
/api/auth
/api/users
/api/categories
/api/events
/api/bookings
/api/notifications
/api/reports
/api/settings
/health
```

Use:

- GET for retrieval.
- POST for creation and business actions.
- PUT or PATCH for updates.
- DELETE where appropriate.

Return appropriate HTTP status codes, including:

- 200 OK.
- 201 Created.
- 204 No Content.
- 400 Bad Request.
- 401 Unauthorized.
- 403 Forbidden.
- 404 Not Found.
- 409 Conflict.
- 500 Internal Server Error.

Use standardized Problem Details responses for API errors.

Provide Swagger/OpenAPI documentation with authentication support for development and secure testing.

# 14. Testing Requirements

Implement meaningful automated tests using xUnit.

Prioritize tests covering:

- Valid event creation.
- Invalid capacity.
- Invalid event dates.
- Duplicate booking prevention.
- Successful booking.
- Booking a full event.
- Waitlist creation.
- Waitlist promotion after cancellation.
- Concurrent booking requests for the final seat.
- Booking a cancelled event.
- Unauthorized event modification.
- Organiser ownership enforcement.
- Role-based access restrictions.
- Registration and authentication validation.

Use integration tests against a relational database for critical transaction and concurrency behavior.

Do not rely exclusively on EF Core InMemory tests for database constraints or concurrency guarantees.

Run all available tests before declaring the implementation complete.

Do not fabricate passing test results.

# 15. GitHub Repository Requirements

Prepare the repository according to Wipro's evaluation criteria.

Include:

- Professional repository structure.
- Appropriate .gitignore.
- Clear README.md.
- Architecture documentation.
- Database documentation.
- API documentation.
- Environment configuration examples.
- Setup instructions.
- Deployment instructions.
- Testing instructions.

Provide a recommended branching strategy:

```text
main
develop
feature/authentication
feature/event-management
feature/booking-management
feature/frontend
feature/reporting
feature/ci-cd
```

Use meaningful and atomic commits during actual development.

Do not fabricate commit history, contribution activity, authorship, or pull requests.

The repository must belong to my personal GitHub account.

Do not publish the repository or push code to my account without my explicit approval.

# 16. GitHub Actions CI/CD

Create functional GitHub Actions workflows inside:

```text
.github/workflows/
```

## Continuous Integration

Run on pushes and pull requests.

The pipeline must:

1. Check out the repository.
2. Install the appropriate .NET SDK.
3. Restore NuGet packages.
4. Build the backend in Release configuration.
5. Run automated backend tests.
6. Install frontend dependencies using the committed lockfile.
7. Build the React frontend.
8. Fail the workflow if any required build or test fails.
9. Publish relevant artifacts when appropriate.

## Continuous Deployment

Create a deployment workflow for successful main branch updates.

Requirements:

- Build and test before deployment.
- Deploy the application to Azure App Service.
- Use secure GitHub Actions secrets or Azure OIDC authentication.
- Document required Azure and GitHub configuration.
- Configure environment-based settings.
- Never expose deployment credentials in source control.
- Include a post-deployment health check.

Do not claim that workflows have executed successfully unless actual GitHub Actions results confirm it.

# 17. Azure Deployment

Prepare the application for affordable Azure deployment.

Prefer hosting the built React frontend and ASP.NET Core API together on a single Azure App Service, with Azure SQL Database, when supported by available resources.

Ensure:

- Correct production frontend routing.
- Proper API routing.
- Environment variables and connection strings.
- Secure JWT configuration.
- HTTPS.
- Database migration procedure.
- Application logging.
- Health check endpoint.
- Production configuration.
- Proper handling of deployment failures.

Verify current Azure service availability, free-tier eligibility, and pricing before provisioning resources.

Do not assume every Azure service or deployment slot is free.

Do not create paid resources without my explicit approval.

If account access is unavailable, provide complete manual deployment instructions and the required configuration files.

# 18. Windows-Friendly Local Setup

I use Windows and VS Code.

Make the project easy to run locally.

Provide:

- Clear prerequisite list.
- Exact installation commands.
- Database setup instructions.
- Configuration templates.
- Automatic or documented migration commands.
- Frontend and backend startup commands.
- Troubleshooting instructions.

Where practical, provide Windows-friendly PowerShell scripts such as:

```text
scripts/setup.ps1
scripts/start.ps1
scripts/test.ps1
```

Scripts must display meaningful errors and must not silently close when setup or startup fails.

Do not require Docker for normal local development.

Ensure a beginner can follow the README without guessing missing steps.

# 19. Code Quality Requirements

Write professional, human-readable code.

Requirements:

- Meaningful variable, method, class, and file names.
- Small and focused methods.
- Consistent naming conventions.
- Appropriate comments explaining important business decisions.
- Avoid unnecessary comments explaining obvious syntax.
- Avoid duplicate code.
- Avoid dead code.
- Avoid oversized controllers and components.
- No placeholder implementations for required features.
- No unnecessary abstractions.
- No hardcoded business data.
- No unused dependencies.
- Clear separation of responsibilities.

Keep implementation understandable for a junior developer who will later explain the project in a technical interview.

# 20. Documentation and Viva Preparation

Create the following documentation:

```text
README.md
docs/ARCHITECTURE.md
docs/DATABASE.md
docs/API.md
docs/DEPLOYMENT.md
docs/TESTING.md
docs/PROJECT-EXPLANATION.md
docs/VIVA-QUESTIONS.md
docs/DEMO-WALKTHROUGH.md
```

The project explanation must include:

- Complete application workflow.
- Frontend-to-backend communication.
- Authentication and JWT workflow.
- Role-based authorization.
- Clean Architecture.
- Entity Framework Core.
- Dependency injection.
- Database relationships.
- Booking and waitlist logic.
- Concurrency control.
- GitHub Actions.
- Azure deployment.

Use simple English for explanatory documentation.

Create a 5–10 minute demo walkthrough covering all three user roles, booking, capacity management, reports, CI/CD, and deployment.

# 21. Development Execution Strategy

Follow these phases without unnecessary interruptions.

## Phase 1: Foundation

- Analyze attached requirements.
- Establish architecture.
- Create solution and projects.
- Configure database.
- Implement authentication and roles.

## Phase 2: Core Backend

- Event management.
- Booking management.
- Capacity control.
- Waitlist.
- Notifications.
- Attendance.
- Reports.

## Phase 3: Frontend

- Build professional UI.
- Implement role-specific dashboards.
- Integrate real APIs.
- Complete end-to-end user journeys.

## Phase 4: Validation and Deployment

- Build frontend and backend.
- Run automated tests.
- Fix discovered errors.
- Validate security-sensitive operations.
- Configure GitHub Actions.
- Prepare Azure deployment.
- Complete documentation.

Make reasonable technical decisions independently. Ask for clarification only when essential information or account authorization is required.

Prioritize completing the required functionality within the deadline.

# 22. Definition of Done

Do not declare the project complete until the following are implemented and verified wherever the execution environment permits:

- All three roles work.
- Authentication and authorization work correctly.
- Events can be created, edited, published, and cancelled.
- Participants can browse and register for events.
- Duplicate registrations are prevented.
- Capacity is enforced.
- Waitlist promotion works.
- Bookings can be cancelled.
- Notifications are functional.
- Dashboards use actual data.
- Reports can be generated.
- Frontend communicates with the real backend.
- Database migrations are available.
- Frontend and backend builds succeed.
- Automated tests are implemented and executed.
- GitHub Actions workflows are configured.
- Azure deployment configuration is available.
- Documentation is complete.

If any feature cannot be implemented or verified, explicitly report the limitation and remaining steps.

Do not hide errors, use fake functionality, or present unverified work as successfully tested.

# 23. Final Deliverables

Provide:

1. Complete frontend and backend source code.
2. Complete database models and migrations.
3. Automated test suite.
4. GitHub Actions CI/CD workflows.
5. Azure deployment configuration.
6. Windows setup and startup scripts.
7. Architecture and ER diagrams.
8. Professional README.
9. Project explanation and viva questions.
10. Demo walkthrough.
11. Build and test results.
12. A requirements traceability checklist mapping the original Wipro PPT requirements to their implementation status.

Provide the complete project as a downloadable ZIP if supported by the environment.

Clearly distinguish completed implementation, verified functionality, and remaining account-dependent deployment steps.

Start implementation now, beginning with the attached Wipro requirements and project foundation.