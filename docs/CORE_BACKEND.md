# EventHub backend behavior

## Event lifecycle and access

An organiser owns each event. Administrators can manage every event and specify an active organiser when creating one. Organisers can create and manage their own events. The catalogue shows published events through their end time. A participant can still retrieve the details of an event in their booking history. Browse results omit meeting links. Only the organiser, an administrator, or a confirmed participant on a current published event can see a link in the details response.

A new event starts as Draft. An empty draft can be deleted. Publishing requires open registration. A published event can be cancelled before its end, or completed once it ends. Editing stops when an event starts or reaches a terminal status. The deadline can equal the start. Registration closes at the earlier applicable boundary, using UTC instants. Cancellation of a published event closes all active bookings and creates recipient notifications in the same transaction. History remains queryable.

## One seat under simultaneous requests

All application paths that change seats, event status, attendance or reminders acquire the same SQL Server update lock on the event's primary key inside an explicit transaction. Only after obtaining it does a request count confirmed seats or read the waitlist. The transaction saves the booking change and its notifications together. SQL Server releases the lock on commit or rollback. A second writer for that event then sees the committed changes. Different events use independent keys, subject to normal SQL Server lock management. The filtered unique index on event and participant is a separate database safeguard against duplicate active bookings. The design assumes seat-changing writes go through these application services. [SQL Server table hints](https://learn.microsoft.com/en-us/sql/t-sql/queries/hints-transact-sql-table)

| Operation | Committed result |
|---|---|
| Register with capacity | One confirmed booking and confirmation notice |
| Register when full | One waitlisted booking and waitlist notice |
| Repeat while an active entry exists | Same booking for an unkeyed retry or matching key. A different explicit key receives 409. |
| Retry a prior keyed request after cancellation | Returns that cancelled booking. Use a new key for a deliberate new registration. |
| Cancel a confirmed booking before start | Keep history and fill the freed seat if registration is still open |
| Cancel a waiting booking | Close the entry without changing confirmed seats |
| Increase capacity while registration is open | Fill available seats from the queue before accepting later requests |
| Reduce below confirmed count | 409. Existing reservations are preserved. |

FIFO follows arrival **at the event lock**. Under the lock, the service assigns an enqueue time later than the previous stored time if the clock ties or moves backward. Queries use CreatedAt followed by booking ID for a deterministic tie-break on older rows. Promotion skips and closes entries for inactive or ineligible accounts. Replaying a cancellation has no further effect. After the deadline there is no automatic promotion. Cancelled and completed events do not accept new bookings.

## Attendance, notifications and recovery

Attendance is separate from booking status. The owner or admin can set Unmarked, Present or Absent for confirmed bookings after an event starts, including completed events. The attendance export includes confirmed participants. The registration export includes full booking history. CSV strings are quoted and escaped and spreadsheet formula prefixes are neutralized.

The reminder worker scans SQL once per minute, for up to 100 eligible events per scan. It notifies currently confirmed, active participants within the configurable 1–168 hour lead time (default 24 hours). Every scan rechecks eligibility under the event lock. A unique reminder booking index prevents duplicate delivery. A server restart resumes future eligible reminders. A server offline throughout the reminder window cannot deliver a timely reminder. The admin trigger uses the same code as the worker.

Identity reset tokens expire after 20 minutes. Reset, role changes and deactivation invalidate old JWTs. Only administrators may manage roles or account activity. Self-demotion and self-deactivation are rejected. Profile edits accept a display name only. Recovery requests accept the same response for an unknown address and an eligible address when delivery is configured. A per-IP limiter allows 12 recovery requests per 10 minutes. Protect the Data Protection key ring and use a persistent shared ring if hosting multiple API instances.

In Development the private user-profile mailbox is enabled in development settings. After submitting an email to forgot-password, inspect the newest matching JSON file in **%LOCALAPPDATA%\EventHub\reset-mail** on Windows. Supply its email and token to reset-password with a new strong password, then delete the file. Token access requires access to the OS user's profile. Stale mailbox files are cleaned on later deliveries. On Linux the directory and files are created with owner-only permissions. The directory is outside the web root. No API lists it. In production configure Recovery__Smtp__Host, Recovery__Smtp__Port (default 587), Recovery__Smtp__From, and any required Recovery__Smtp__User and Recovery__Smtp__Password through server configuration. STARTTLS is enabled. Without SMTP configuration the production endpoint returns 503. Actual external email delivery is **NOT VERIFIED**.

## Reports

| Role | Coverage and calculation |
|---|---|
| Super Admin | Counts of all accounts and their current role memberships, events by state, booking rows by current status, UTC registrations per day over the last 30 calendar days with activity, events per category, and 15 most recent notification entries |
| Event Organiser | Own events and bookings, all-history confirmed/waiting counts and attendance, next published events' total capacity and free seats, weighted utilization (confirmed seats divided by capacity), and 10 newest registrations |
| Participant | Own booking counts by status, next 20 future confirmed or waitlisted bookings on published events, and 10 newest notifications |
| Event owner or admin | Per-event seats, booking and attendance counts. CSV exports support an optional event ID and always respect the caller's scope. |

Upcoming means published with a future start. Summary fields are live aggregates and can move between requests. The recent activity feed is notification history. It is not a security audit log. See [API contracts](API.md) and [verification](VERIFICATION_REPORT.md).
