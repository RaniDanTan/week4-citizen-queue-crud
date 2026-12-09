@'
# Week 7-8 Task Board & Verification Plan (Week4_CitizenQueue_Crud)

## Task Board (Backlog | Doing | Review | Done)
- **Backlog:** Secondary Windows user/PC install test; connection string config externalization (Could/Won't for current build)
- **Doing:** Conduct UAT with consenting volunteer testers using synthetic data; finalize README and architecture documentation
- **Review:** Code/PR review for documentation and test verification updates
- **Done:** LoginForm + salted PBKDF2 AuthService + EnsureUsersTableExists; parameterized CRUD + priority 1-4 validation; CSV export + AppData app.log; Release builds v1.0.0 and v1.0.1

## Prioritized User Stories
- **Must:** Sign in as `ana` with valid credentials; reject invalid credentials without leaking account existence; Add, Read/Refresh, Update, and Delete queue items in `dbo.QueueItems` (`.\SQLEXPRESS`, `Week4_CitizenQueue_Test`); validate Citizen Name, Service Type, and Priority (1-4).
- **Should:** Export queue records to CSV; write non-sensitive runtime events and `lastUser` setting to `%AppData%\Week4_CitizenQueue_Crud\`.
- **Could:** Publish versioned Release builds (`publish\v1`, `publish\v2`) with updated `<Version>` and `<ApplicationVersion>` in `.csproj`.
- **Won't:** Store plain-text passwords or log passwords, hashes, salts, or connection strings.

## Verification Worksheet Draft (Synthetic Test Data Only)
| Test / Task | Expected | Actual | Pass / Fail | Evidence |
| --- | --- | --- | --- | --- |
| Valid login (`ana`) | Opens `Form1` with signed-in user and version in title bar | Opens `Form1` (`User: ana`) | Pass | Login & main form test |
| Invalid login | Rejects sign-in with generic error and logs `WARN` without password | Rejected and logged to `app.log` | Pass | `app.log` entry |
| Add queue item (synthetic name, priority 1-4) | Inserts row in `dbo.QueueItems` and shows `"Record saved."` | Inserted and displayed `"Record saved."` | Pass | Grid + status bar screenshot |
| Update & Delete queue item | Updates or removes selected row in `dbo.QueueItems` | Updated/deleted and refreshed grid | Pass | Grid + status bar screenshot |
| Export CSV & AppData log | Writes `.csv` file and logs action in `%AppData%\Week4_CitizenQueue_Crud\app.log` | Exported rows and wrote log line | Pass | Notepad / `app.log` screenshot |
'@ | Set-Content -Path .\WEEK7_8_PLAN.md -Encoding UTF8