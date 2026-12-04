# EventHub API

Development base URL is `http://localhost:5080`. Open `/swagger` and paste the access token into **Authorize** for protected operations. The frontend uses the Fetch API, sends JSON and attaches `Authorization: Bearer <token>` only to authenticated calls. Successful reads return typed JSON. Status-only successes return an empty response. Errors return Problem Details; validation errors can include a field-to-messages `errors` object.

| Method and path | Access | Body | Success and expected errors |
|---|---|---|---|
| POST /api/auth/register | Public | displayName, email, password | 201 with account and Location; 400 invalid/unknown fields; 409 duplicate normalized email |
| POST /api/auth/login | Public | email, password | 200 with accessToken, expiresAt and user; 400 validation; 401 invalid credentials, inactive or locked account |
| GET /api/auth/me | Signed in | None | 200 with id, displayName, email, roles; 401 invalid session |
| POST /api/auth/logout | Signed in | None | 204; 401 invalid session |
| GET /api/access/admin | Super Admin | None | 204; 401 anonymous/invalid; 403 incorrect role |
| GET /api/access/organiser | Event Organiser | None | 204; 401 or 403 |
| GET /api/access/participant | Participant | None | 204; 401 or 403 |
| GET /health | Public | None | 200 with status healthy while API is serving |
| GET /health/ready | Public | None | 200 with status ready if the Phase 2 settings row and three roles are available; otherwise 503 |

Registration enforces email length ≤256, display name length 1–100 after whitespace validation, and a password 12–128 characters long with upper/lowercase, digit and non-alphanumeric character. Unknown JSON fields are rejected. The API derives the user identifier from a validated JWT. Expiry, changed stored roles, deactivation or revoked security stamp require a new login.

## Configuration

| Key | Supplied by | Purpose |
|---|---|---|
| ConnectionStrings__EventHub | user-secrets or server environment | SQL Server connection |
| Jwt__SigningKey | user-secrets or server environment | Random Base64 key with at least 32 decoded bytes |
| Jwt__Issuer, Jwt__Audience, Jwt__LifetimeMinutes | appsettings with optional environment overrides | Token issuer, client audience and validity of 1–60 minutes |
| Cors__Origins__0 | environment or development settings | First exact trusted browser origin; use successive indexes for more |
| DevelopmentSeed__Enabled | initializer process | Opt in to creating example accounts in Development |
| DevelopmentSeed__{Admin,Organiser,Participant}__{Email,Password} | initializer process only | All three seed account inputs, e.g. DevelopmentSeed__Admin__Email |
| VITE_API_BASE_URL | optional frontend build environment | Public origin when hosting the API separately; default same-origin proxy |

To use your own development seed emails, set the six seed values and the enable flag in a local process, set `ASPNETCORE_ENVIRONMENT=Development`, and run the initializer command in DATABASE.md. Supply passwords through your process/secret manager. Clear the variables after initialization. Repeated setup checks role membership and preserves existing password hashes.

## Phase 2 operations

The downloadable [OpenAPI contract](openapi.json) contains request fields, required values, type definitions, query names and response structures. You can import it into an API client. Admin denotes Super Admin. Owner denotes the event's Event Organiser. Responses serialize camelCase fields and enum names as strings. Use ISO 8601 timestamps with offsets and UUID strings for identifiers.

| Operation | Access | JSON input | Success with response type |
|---|---|---|---|
| GET /api/admin/users | Admin | empty | 200 UserViewPage |
| POST /api/admin/organisers | Admin | RegisterRequest | 201 UserView |
| PUT /api/admin/users/{id}/role | Admin | RoleInput | 200 UserView |
| PUT /api/admin/users/{id}/active | Admin | ActiveInput | 200 UserView |
| GET /api/admin/settings | Admin | empty | 200 SettingsInput |
| PUT /api/admin/settings | Admin | SettingsInput | 200 SettingsInput |
| POST /api/admin/reminders/run | Admin | empty | 200 ReminderResult |
| POST /api/events/{eventId}/bookings | Participant | empty | 200 BookingReceipt |
| POST /api/events/{eventId}/participants/{participantId}/booking | Owner / admin | empty | 200 BookingReceipt |
| POST /api/events/{eventId}/bookings/{id}/cancel | Booking holder / owner / admin | empty | 200 BookingReceipt |
| GET /api/bookings/mine | Participant | empty | 200 BookingRowPage |
| GET /api/bookings/{id} | Booking holder / owner / admin | empty | 200 BookingRow |
| GET /api/bookings | Admin | empty | 200 BookingRowPage |
| GET /api/events/{eventId}/participants | Owner / admin | empty | 200 BookingRowPage |
| PUT /api/events/{eventId}/bookings/{id}/attendance | Owner / admin | AttendanceInput | 200 BookingReceipt |
| GET /api/events/{eventId}/attendance | Owner / admin | empty | 200 AttendanceSummary |
| GET /api/categories | Signed in | empty | 200 CategoryViewPage |
| POST /api/categories | Admin | CategoryInput | 201 CategoryView |
| PUT /api/categories/{id} | Admin | CategoryInput | 200 CategoryView |
| DELETE /api/categories/{id} | Admin | empty | 204 empty |
| GET /api/events | Signed in | empty | 200 EventViewPage |
| POST /api/events | Owner / admin | EventInput | 201 EventView |
| GET /api/events/managed | Owner / admin | empty | 200 EventViewPage |
| GET /api/events/{id} | Signed in | empty | 200 EventView |
| PUT /api/events/{id} | Owner / admin | EventInput | 200 EventView |
| DELETE /api/events/{id} | Owner / admin | empty | 204 empty |
| POST /api/events/{id}/publish | Owner / admin | empty | 200 EventView |
| POST /api/events/{id}/cancel | Owner / admin | empty | 200 EventView |
| POST /api/events/{id}/complete | Owner / admin | empty | 200 EventView |
| GET /api/notifications | Signed in | empty | 200 NotificationViewPage |
| GET /api/notifications/unread-count | Signed in | empty | 200 UnreadCount |
| POST /api/notifications/{id}/read | Signed in | empty | 204 empty |
| POST /api/notifications/read-all | Signed in | empty | 204 empty |
| POST /api/auth/forgot-password | Public | EmailInput | 202 empty |
| POST /api/auth/reset-password | Public | ResetInput | 204 empty |
| PUT /api/auth/profile | Signed in | ProfileInput | 200 UserView |
| GET /api/reports/admin | Admin | empty | 200 AdminReport |
| GET /api/reports/organiser | Organiser | empty | 200 OrganiserReport |
| GET /api/reports/participant | Participant | empty | 200 ParticipantReport |
| GET /api/reports/events/{id} | Owner / admin | empty | 200 EventReport |
| GET /api/reports/registrations.csv | Owner / admin | empty | 200 CSV file |
| GET /api/reports/attendance.csv | Owner / admin | empty | 200 CSV file |

### Calling sequence

1. Sign in at POST /api/auth/login. In Swagger click **Authorize** and enter the returned accessToken.
2. As admin, create a category with `{"name":"Workshops"}`. Pass its id when the organiser creates an event. EventInput requires title, description, categoryId, type, startsAt, endsAt, registrationClosesAt and positive capacity. For Offline send venue. For Online send an absolute HTTPS meetingLink. Admin creators also specify organiserId.
3. Publish the draft using its returned id. A signed-in participant can browse published events, then POST to /api/events/{eventId}/bookings with an empty body. Use a fresh UUID in the optional Idempotency-Key header for each distinct intended registration and keep that key on retries.
4. The booking receipt has id, eventId, participantId, status and attendance. Full events return a successful Waitlisted receipt. Use booking id and eventId for cancellation. Fetch the event details again after promotion to obtain meeting access.
5. To mark attendance after start, PUT `{"attendance":"Present"}` on the attendance route. Download the CSV endpoints with the bearer header. Use registrations.csv for bookings of all statuses and attendance.csv for confirmed participants.

### Filters, errors and integration details

- Paged JSON has items, total, pageNumber and pageSize. page begins at 1, pageSize defaults to 20 and allows 1–100. Search is supported for events, categories, bookings and users. Event sort accepts start, start-desc or title. Event filters include categoryId, status, type, from (inclusive) and until (exclusive). Booking filters include eventId, status and attendance. For an inbox, use unread=true and the paging fields.
- Status changes, cancellation, registration and read actions accept an empty body. A read action, deletion or successful password reset returns 204. Forgot-password returns 202 with an empty body if delivery is configured. An expired reset or invalid new password returns 400.
- A 400 response means invalid input, 401 means the session is missing or invalid, 403 means the caller lacks permission, 404 means the resource is absent or hidden, and 409 means the change conflicts with current state. Recovery can return 429 or 503. Use the response's Problem Details title and optional errors dictionary. A cancellation replay returns the stored Cancelled receipt.
- New public registrations receive Participant. User mutations accept exactly the documented fields. Admin role input accepts Super Admin, Event Organiser or Participant. ActiveInput takes a boolean isActive. A role change or account deactivation invalidates old JWTs.
- Authenticated reports, the recovery mailbox, availability math, history visibility and notification timing are described in [backend behavior](CORE_BACKEND.md).
