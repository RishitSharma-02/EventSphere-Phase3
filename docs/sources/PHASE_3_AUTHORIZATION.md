# Phase 3: Enterprise Frontend, API Integration and Continuous Integration

I approve the reported Phase 2 verification results for continued development.

Continue developing the existing verified EventHub Phase 2 codebase.

Follow the original Wipro Capstone PPT, approved 23-point Master Prompt, and Mandatory Accuracy and Verification Protocol.

Implement ONLY Phase 3.

Do not rebuild the project from scratch.

Native Windows/LocalDB execution and external email delivery remain NOT VERIFIED. Preserve these limitations in the project documentation until actual verification is performed.

# 1. Existing Project Recovery and Baseline Verification

Before making any changes:

- Confirm that the complete EventHub Phase 2 source code is accessible.
- If the temporary workspace has been removed, recover the exact delivered Phase 2 archive.
- Inspect the existing frontend, backend, migrations, API contracts, and project tracking documents.
- Preserve all working Phase 1 and Phase 2 functionality.
- Verify the existing 52 backend tests.
- Establish a baseline backend and frontend build.
- Inspect actual API endpoints, DTOs, validation rules, authorization requirements, and response structures.

Do not invent API endpoints or assume request and response contracts.

If the existing Phase 2 source cannot be recovered, explicitly report the blocker instead of silently rebuilding a different implementation.

# 2. Frontend Technology Stack

Use:

- React.js with JavaScript.
- Vite.
- Bootstrap 5.
- Custom CSS.
- React Router.
- Existing API communication approach.
- Lucide icons.
- Recharts where appropriate for meaningful dashboard visualizations.

Preserve compatible existing dependency versions and lockfiles.

Do not introduce TypeScript, Angular, Next.js, Redux, or unnecessary frameworks.

Use React Context and local component state where sufficient.

# 3. Enterprise UI/UX Design System

Act as an experienced enterprise SaaS product designer.

The application should look like a professionally developed corporate event management product, not a generic AI-generated dashboard or basic college project.

Create a consistent design system covering:

- Professional navy, slate, white, and neutral gray color palette.
- Accessible semantic colors for success, warning, error, and informational states.
- Consistent typography.
- Professional spacing and alignment.
- Clear visual hierarchy.
- Subtle borders and shadows.
- Restrained corner radius.
- Consistent form fields.
- Professional data tables.
- Buttons and dropdown menus.
- Status indicators.
- Modal dialogs.
- Toast notifications.
- Loading indicators.
- Skeleton loading states.
- Empty states.
- Error states.
- Pagination.
- Responsive layouts.

Avoid:

- Excessive gradients.
- Glassmorphism.
- Neon colors.
- Oversized headings.
- Excessively rounded cards.
- Unnecessary decorative elements.
- Emoji-based icons.
- Excessive animations.
- Generic AI-generated marketing content.
- Unnecessary hero sections inside dashboards.
- Cluttered interfaces.
- Repetitive card-heavy layouts.

Prioritize usability, readability, accessibility, consistency, and practical business workflows.

Do not simply apply an unmodified Bootstrap template.

# 4. Application Layout

Create reusable application layouts with:

- Professional collapsible sidebar.
- Top navigation bar.
- Page titles.
- Breadcrumb navigation.
- User profile dropdown.
- Notification indicator with actual unread count.
- Role-specific navigation menus.
- Responsive mobile navigation.
- Consistent content containers.
- Contextual page actions.

The interface should automatically adapt to the authenticated user's role.

Unauthorized navigation items should not be displayed, but all security decisions must remain enforced by the backend.

# 5. Authentication and Account Pages

Complete and polish:

- Login page.
- Participant registration page.
- Forgot password page.
- Reset password page.
- Profile page.
- Change password functionality where supported by existing APIs.
- Logout flow.
- Unauthorized access page.
- Page not found screen.

Preserve the existing verified authentication mechanism.

Ensure:

- JWT handling follows existing security decisions.
- Protected routes work correctly.
- Session expiration is handled.
- Invalid credentials show meaningful errors.
- Forms have validation.
- Password visibility controls are accessible.
- Duplicate form submissions are prevented.
- Deactivated accounts are handled appropriately.
- Public registration cannot assign privileged roles.

Do not expose development password-reset mechanisms in production.

# 6. Super Admin Interface

Implement a complete, functional Super Admin portal.

## Dashboard

Display actual backend data for:

- Total users.
- Total participants.
- Total organisers.
- Total events.
- Published events.
- Upcoming events.
- Total registrations.
- Booking trends.
- Event category distribution.
- Recent activity.

Use professional statistics cards, charts, and compact tables.

## User Management

Implement:

- User listing.
- Search and filtering.
- Pagination.
- User details.
- Create organiser accounts.
- Role management.
- Account activation and deactivation.
- Confirmation dialogs for sensitive actions.

## Event Administration

Implement:

- View all events.
- Search and filter events.
- Event details.
- Appropriate administrative event actions supported by existing APIs.
- Event status indicators.

## Category Management

Implement:

- View categories.
- Create categories.
- Edit categories.
- Delete or deactivate eligible categories.
- Display backend validation errors.

## Reports and Settings

Implement:

- System-wide registration reports.
- Attendance reports.
- Relevant CSV export.
- Basic application settings supported by existing backend functionality.

All pages must communicate with actual Phase 2 APIs.

# 7. Event Organiser Interface

Implement a complete Event Organiser portal.

## Dashboard

Display:

- Total owned events.
- Upcoming events.
- Confirmed bookings.
- Available seats.
- Waitlisted participants.
- Capacity utilization.
- Attendance statistics.
- Recent registrations.

## Event Management

Implement:

- Event listing.
- Create event form.
- Edit event form.
- Event details.
- Publish event.
- Cancel event.
- Complete event.
- Delete eligible draft events.
- Category selection.
- Online/offline event configuration.
- Registration deadlines.
- Capacity management.
- Search, filtering, sorting, and pagination.

Use backend-defined event lifecycle rules.

Only display actions appropriate to the current event status and user permissions.

## Participant Management

Implement:

- Registered participant list.
- Waitlist view.
- Booking status indicators.
- Participant search and filtering.
- Authorized booking management.
- Available seat information.
- Attendance marking.
- Attendance updates.
- CSV export.

Clearly communicate event capacity and registration status.

Do not calculate authoritative booking availability exclusively on the frontend.

## Reports

Implement professional event-specific reports using actual backend data.

# 8. Participant Interface

Implement a polished participant-facing experience.

## Dashboard

Display:

- Upcoming booked events.
- Confirmed bookings.
- Waitlisted bookings.
- Cancelled bookings.
- Recent notifications.

## Event Discovery

Implement:

- Published event listing.
- Search.
- Category filtering.
- Online/offline filtering where supported.
- Date filtering where supported.
- Event cards or accessible list layouts.
- Available seats.
- Registration status.
- Event details.

Event information must come from the backend.

If event images are not supported by the existing data model, use professional category-based visual treatments rather than broken image URLs or invented image data.

## Booking Experience

Implement:

- Event registration.
- Booking confirmation.
- Waitlist registration.
- Booking status display.
- Booking cancellation.
- Confirmation dialogs.
- Booking history.
- Clear feedback after successful or failed operations.

The frontend must correctly distinguish between confirmed and waitlisted bookings.

Do not display a successful booking confirmation if the backend returned a waitlisted status.

Refresh relevant data after each booking operation.

## Profile and Notifications

Implement:

- Profile management.
- Notification listing.
- Unread notification count.
- Mark notification as read.
- Mark all notifications as read.
- Booking confirmation notifications.
- Cancellation notifications.
- Waitlist promotion notifications.
- Upcoming event reminders when available.

# 9. Frontend Code Architecture

Maintain a professional, feature-oriented React structure.

Use the existing frontend architecture and extend it where necessary.

Organize responsibilities into:

- components/common
- components/forms
- components/tables
- components/charts
- layouts
- pages/auth
- pages/admin
- pages/organiser
- pages/participant
- features/events
- features/bookings
- features/users
- features/notifications
- services
- context
- hooks
- routes
- utils
- styles

Requirements:

- Reusable UI components.
- Small, focused React components.
- Meaningful file and function names.
- Centralized API configuration.
- Consistent error handling.
- Separation of business workflows, API communication, and presentation.
- Shared status formatting utilities.
- Reusable pagination and filtering components.
- Consistent date and time formatting.
- Minimal code duplication.
- No unused dependencies.
- No unnecessarily large components.

Keep the code understandable to a junior developer.

# 10. Real API Integration

This is a mandatory requirement.

Connect every implemented page to actual backend functionality.

Before integrating each feature:

- Inspect the existing controller.
- Inspect the relevant request and response DTOs.
- Verify required HTTP methods.
- Verify authorization requirements.
- Verify filtering and pagination parameters.
- Verify date and time formats.
- Verify error response structures.

Handle:

- Loading states.
- Empty responses.
- Network failures.
- HTTP 400 validation errors.
- HTTP 401 unauthorized responses.
- HTTP 403 forbidden responses.
- HTTP 404 not found responses.
- HTTP 409 conflict responses.
- HTTP 500 server errors.

Do not use mock API responses, hardcoded dashboard statistics, fake charts, simulated bookings, or frontend-only business logic.

Development seed records are acceptable only when persisted through the actual database setup and clearly identified as development data.

If an essential API contract is missing, implement the smallest justified backend change and add appropriate regression tests.

Document every backend modification.

# 11. Responsive Design and Accessibility

Verify the application at representative desktop, tablet, and mobile viewport sizes.

Ensure:

- Navigation works on small screens.
- Tables remain usable.
- Forms fit the viewport.
- Buttons are accessible.
- Keyboard navigation works.
- Inputs have meaningful labels.
- Focus states are visible.
- Text has adequate contrast.
- Dialogs handle focus appropriately.
- Statuses are not communicated through color alone.
- No unexpected horizontal page overflow.
- No overlapping or clipped text.

Do not hide essential functionality on mobile devices.

# 12. GitHub Actions Continuous Integration

Implement the CI requirements from the Wipro PPT.

Create or update:

`.github/workflows/ci.yml`

The workflow must run on appropriate pushes and pull requests.

It must:

1. Check out the repository.
2. Install the compatible .NET SDK.
3. Restore pinned NuGet dependencies.
4. Build the backend in Release configuration.
5. Run all backend tests.
6. Install frontend dependencies using npm ci.
7. Run implemented frontend tests.
8. Build the React frontend.
9. Fail if a required test or build fails.

Provide a suitable SQL Server test environment for tests that require real relational database behavior.

Do not silently replace or skip critical concurrency tests.

Use secure configuration and avoid hardcoded credentials.

Do not claim the GitHub Actions workflow has passed unless it has actually executed successfully on GitHub.

If repository access is unavailable, validate the equivalent build and test commands locally and mark hosted CI execution as NOT VERIFIED.

Do not publish to GitHub without my explicit approval.

# 13. Frontend and End-to-End Testing

Add meaningful automated frontend tests and browser-based end-to-end tests using compatible tools.

Verify complete user journeys against the actual ASP.NET Core API and SQL Server database.

## Super Admin Journey

- Login.
- View dashboard.
- Create or manage an organiser.
- Manage categories.
- View events and reports.
- Export CSV.
- Logout.

## Event Organiser Journey

- Login.
- Create event.
- Edit event.
- Publish event.
- View participant registrations.
- View waitlisted participants.
- Manage attendance.
- View reports.
- Logout.

## Participant Journey

- Register.
- Login.
- Browse published events.
- View event details.
- Register for an available event.
- Join a waitlist for a full event.
- View booking history.
- Cancel an eligible booking.
- View notifications.
- Logout.

Also verify:

- Role-based route restrictions.
- Session expiration.
- Validation errors.
- Unauthorized API access.
- Empty database states.
- Failed API requests.
- Responsive navigation.
- Browser console errors.
- Broken network requests.
- All important buttons and forms.

Verify both desktop and mobile browser journeys.

# 14. Visual Quality Verification

Do not consider the frontend complete merely because the React build succeeds.

Inspect actual rendered browser screenshots of the major pages.

Review:

- Layout consistency.
- Typography.
- Alignment.
- Spacing.
- Data table usability.
- Form usability.
- Responsive behavior.
- Visual hierarchy.
- Accessibility.
- Overflow and clipping.
- Consistent use of components.

Capture actual screenshots of:

- Login page.
- Super Admin dashboard.
- User management.
- Organiser dashboard.
- Event creation form.
- Participant management.
- Participant event discovery.
- Event details.
- Booking history.
- Reports.
- Representative mobile views.

Do not provide fabricated screenshots or design mockups as evidence of the working application.

# 15. Preserve Existing Backend Functionality

Preserve all 52 existing backend tests and verified Phase 2 behavior.

Do not weaken:

- Authentication.
- Role-based authorization.
- Organiser ownership enforcement.
- Duplicate booking prevention.
- SQL Server transactions.
- Concurrent booking protection.
- Capacity validation.
- FIFO waitlist ordering.
- Waitlist promotion.
- Account deactivation.
- Notifications.
- Database constraints.
- Migration history.

Re-run all backend tests after frontend integration and after any backend modifications.

# 16. Windows Setup and Startup

Preserve the existing Windows-friendly scripts and documentation.

My environment contains:

- Windows.
- VS Code.
- .NET SDK 10.0.404.
- Node.js 22.14.0.
- npm 11.3.0.
- Git 2.53.0.
- SQL Server 2022 Express LocalDB.
- MSSQLLocalDB instance.

Maintain clear instructions for:

- Fresh installation.
- Upgrading from Phase 1 or Phase 2.
- Trusted downloaded files carrying Mark of the Web.
- PATH configuration.
- Database migrations.
- Development account setup.
- Starting frontend and backend.
- Troubleshooting.

Do not require Docker for ordinary local development.

Do not disable Windows security globally.

# 17. Documentation Updates

Update:

- README.md
- docs/REQUIREMENTS.md
- docs/IMPLEMENTATION_PLAN.md
- docs/PROJECT_STATUS.md
- docs/TECHNICAL_DECISIONS.md
- docs/VERIFICATION_REPORT.md
- docs/API.md
- docs/WINDOWS-UPGRADE.md

Add frontend architecture documentation covering:

- Folder structure.
- React components.
- Authentication context.
- Protected routes.
- API integration.
- Error handling.
- Role-specific layouts.
- Design system.
- Testing strategy.

Maintain the requirements traceability checklist.

Distinguish original Wipro requirements from additional engineering decisions.

# 18. Mandatory Final Verification

Before delivering Phase 3:

1. Restore all dependencies.
2. Build the backend in Release configuration.
3. Run all existing and new backend tests.
4. Verify database migrations.
5. Install frontend dependencies using the lockfile.
6. Run frontend tests.
7. Build the frontend.
8. Start the actual API and SQL Server database.
9. Execute all three role-based end-to-end journeys.
10. Verify real API integration.
11. Inspect desktop and mobile screenshots.
12. Check for console errors and failed network requests.
13. Fix discovered defects.
14. Repeat failed checks.
15. Validate CI workflow configuration.
16. Create the final project ZIP.
17. Extract that exact ZIP into a clean directory.
18. Verify that the extracted deliverable builds and passes the required tests.

Report actual execution evidence.

Do not claim unexecuted checks passed.

# 19. Phase 3 Acceptance Criteria

Phase 3 is complete only when:

- The professional React interface is implemented.
- All three role-specific portals work.
- Authentication remains secure.
- Events can be created, edited, published, and cancelled through the UI.
- Participants can register, join waitlists, and cancel bookings.
- Organisers can manage participants and attendance.
- Admins can manage users and roles.
- Reports display actual data.
- Notifications work through the UI.
- All required forms and actions are functional.
- Loading, empty, and error states are handled.
- Responsive layouts are verified.
- Existing backend functionality remains operational.
- Automated builds and tests succeed.
- GitHub Actions CI workflow is configured.
- Documentation is updated.
- Remaining limitations are explicitly reported.

# 20. Final Deliverables

Provide:

1. Complete updated EventHub project.
2. Phase 3 verification report.
3. Actual backend and frontend build results.
4. Actual automated test results.
5. End-to-end browser test evidence.
6. Actual screenshots of the working application.
7. Updated requirements traceability checklist.
8. GitHub Actions CI workflow.
9. Updated Windows setup instructions.
10. Known issues and limitations.
11. Phase 4 readiness assessment.

Name the deliverables:

- EventHub-Phase3.zip
- EventHub-Phase3-Verification.md
- EventHub-Phase3-Screenshots.zip

Ensure the delivered files actually exist and can be retrieved before claiming successful delivery.

Do not start Azure provisioning, publish the repository, create paid services, or fabricate GitHub history.

Do not begin Phase 4 until I approve Phase 3.

Start implementing Phase 3 now.

Prioritize company-level UI quality, working business functionality, structured code, real API integration, and evidence-based verification.