# Mandatory Accuracy and Verification Protocol

Follow these rules throughout the entire project.

## Source of Truth

- Treat the attached Wipro Capstone PPT as the primary source of requirements.
- Treat the master prompt as the approved project specification, including additional engineering requirements.
- Do not invent Wipro requirements.
- If a requirement is ambiguous, explicitly document your assumption.
- Maintain a requirements traceability checklist.

## Persistent Project Context

Create and maintain the following files:

- `docs/REQUIREMENTS.md`
- `docs/IMPLEMENTATION_PLAN.md`
- `docs/PROJECT_STATUS.md`
- `docs/TECHNICAL_DECISIONS.md`
- `docs/VERIFICATION_REPORT.md`

Update these files after every development phase.

Before starting a new phase, inspect these files and the existing codebase instead of relying exclusively on conversation history.

## Dependency Verification

- Inspect the installed SDK and runtime versions.
- Verify NuGet and npm package compatibility using official documentation.
- Do not invent package names, versions, APIs, methods, or configuration options.
- Use stable and mutually compatible dependencies.
- Preserve dependency lockfiles.

## Implementation Integrity

- Do not generate fake functionality.
- Do not use hardcoded dashboard statistics.
- Do not leave required features as TODOs or placeholders without explicitly reporting them.
- Do not create frontend buttons without implementing their corresponding behavior.
- Verify that frontend API requests match actual backend endpoints, request bodies, and response structures.
- Do not overwrite existing working functionality without a justified reason.
- Do not restart the project from scratch between phases.

## Execution-Based Verification

After implementing each phase:

1. Restore dependencies.
2. Build the backend.
3. Run automated tests.
4. Build the frontend.
5. Validate database migrations against the intended database where possible.
6. Test implemented API endpoints.
7. Verify relevant end-to-end user journeys.
8. Fix discovered errors.
9. Re-run failed checks.

Do not claim successful execution unless you have actually executed the relevant command and inspected its output.

If the environment prevents execution, report the check as NOT VERIFIED.

## Evidence-Based Reporting

Use only these implementation statuses:

- NOT STARTED
- IN PROGRESS
- IMPLEMENTED BUT NOT VERIFIED
- VERIFIED
- BLOCKED
- FAILED

For every completed phase, report:

- Features implemented.
- Files created or modified.
- Commands actually executed.
- Actual build results.
- Actual test results.
- Known bugs.
- Remaining requirements.
- Environment limitations.
- Required manual steps.

Never fabricate test results, deployment URLs, database connections, screenshots, GitHub Actions results, commit history, or Azure deployment status.

Do not declare the project production-ready merely because source code has been generated.

## Phase Control

Implement only the currently authorized development phase.

Stop after completing and verifying that phase. Report its actual status and wait for my approval before beginning the next phase.

Prioritize correctness, simplicity, security, and maintainability over the number of implemented features.

# Phase 1: Foundation and Authentication

Treat the previously provided Master Prompt, Anti-Hallucination Protocol, and attached Wipro Capstone PPT as the complete project specification.

For now, implement ONLY Phase 1. Do not start implementing subsequent phases.

## 1. Environment Verification

- Check installed SDKs, runtimes, and available development tools.
- Verify .NET, NuGet, npm, and database compatibility.
- Select stable and compatible dependency versions.

## 2. Project Foundation

- Create the EventHub solution.
- Establish Clean Architecture.
- Create Domain, Application, Infrastructure, and API projects.
- Configure project references and dependency injection.
- Initialize the React frontend using Vite and JavaScript.
- Establish a professional frontend folder structure.
- Do not use TypeScript.

## 3. Database Foundation

- Configure SQL Server and Entity Framework Core.
- Create entities for Users, Roles, Events, Categories, Bookings, and Notifications.
- Configure entity relationships, indexes, and constraints.
- Generate initial database migrations.
- Configure secure database connection settings.

## 4. Authentication and Authorization

- Implement ASP.NET Core Identity.
- Implement user registration and login.
- Implement JWT authentication.
- Implement secure password hashing.
- Configure three roles: Super Admin, Event Organiser, and Participant.
- Ensure public registration assigns only the Participant role.
- Implement role-based authorization.
- Configure secure development seed accounts.
- Prevent unauthorized access and privilege escalation.

## 5. API Foundation

- Configure Swagger/OpenAPI.
- Configure centralized exception handling.
- Implement request validation.
- Configure consistent API responses.
- Configure CORS and environment variables.
- Implement a health check endpoint.

## 6. Repository and Documentation

- Configure .gitignore.
- Create README.md.
- Provide Windows-friendly setup instructions.
- Create the documentation and project tracking files specified in the Anti-Hallucination Protocol.
- Do not commit secrets or fabricate GitHub activity.

## 7. Mandatory Verification

- Restore backend dependencies.
- Build the backend.
- Install frontend dependencies.
- Build the frontend.
- Validate database migrations where the database is available.
- Test registration and login.
- Test JWT authentication.
- Test role-based authorization.
- Run available automated tests.
- Fix discovered errors and repeat failed checks.

Do not claim successful verification without actual execution evidence.

## 8. Phase 1 Completion Report

Provide:

- Completed features.
- Project folder structure.
- Files created or modified.
- Actual commands executed.
- Actual build and test results.
- Database migration status.
- Local setup and startup instructions.
- Known issues and limitations.
- Requirements traceability checklist.
- Phase 2 readiness assessment.

If execution is blocked by environment limitations, explicitly identify the blocked checks and provide exact commands for running them on my Windows laptop.

Preserve the complete master specification for subsequent phases.

Do not implement event management, booking workflows, complete dashboards, or reporting functionality yet.

Continue developing the same codebase in future phases. Never rebuild the project from scratch.

Start implementing Phase 1 now. Stop after completing the Phase 1 verification report and wait for my approval.
