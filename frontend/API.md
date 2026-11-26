# API contract: Student pages

This is what the frontend expects from the backend. The mock files in `js/mock/`
have exactly these shapes, so if the backend returns the same JSON, the pages
work the moment `USE_MOCK` is set to `false` in `js/config.js`.

- Base URL: `https://localhost:<port>/api`
- Every request (except login) sends `Authorization: Bearer <token>`.
- Dates are sent and returned as `"2026-11-30T10:00:00"`. Times of day as `"10:00:00"`.
- Property names are **camelCase** (ASP.NET Core's default JSON setting).
- Enum values are sent as **strings** (`"Pending"`, not `0`).

## Auth

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| POST | `/auth/login` | `{ email, password }` | `{ token, role, name }`. `role` is `"Student"`, `"Staff"` or `"Administrator"` |

## Appointments

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/appointments/my` | | list of appointments (below) |
| POST | `/appointments` | `{ staffId, timeSlotId, appointmentDate }` | the created appointment |
| PUT | `/appointments/{id}/cancel` | | the updated appointment, or 204 |

Appointment:

```json
{
  "id": 101,
  "appointmentDate": "2026-11-29T10:00:00",
  "startTime": "10:00:00",
  "endTime": "10:30:00",
  "status": "Approved",
  "staffId": 1,
  "staffName": "Dr. Sara Ali",
  "officeNumber": "B-204",
  "officeLocation": "Building B, 2nd floor"
}
```

`status`: `Pending` | `Approved` | `Cancelled`

## Staff and time slots

| Method | Endpoint | Returns |
|---|---|---|
| GET | `/staff` | `[{ id, name, role, departmentName, officeNumber, bio }]` |
| GET | `/timeslots?staffId=1` | slots of that staff member (below) |

Time slot:

```json
{
  "id": 1, "staffId": 1, "day": "Sunday",
  "startTime": "10:00:00", "endTime": "10:30:00",
  "officeNumber": "B-204", "maxCapacity": 3, "booked": 1, "isActive": true
}
```

`booked` = number of non-cancelled appointments on this slot's next date.

## Meetings

| Method | Endpoint | Returns |
|---|---|---|
| GET | `/meetings/my` | meetings the student attends (via `MeetingAttendees`) |

```json
{
  "id": 11, "title": "Graduation project kickoff", "description": "...",
  "startTime": "2026-11-30T11:00:00", "endTime": "2026-11-30T12:00:00",
  "status": "Scheduled", "onlineLink": null,
  "staffName": "Dr. Sara Ali", "officeNumber": "B-204",
  "courseName": "Graduation Project", "requirementsCount": 2
}
```

`status`: `Scheduled` | `Completed` | `Cancelled`

## Requirements and submissions

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/requirements/my` | | requirements from the student's meetings, each with the student's own submission or `null` |
| POST | `/submissions` | `{ requirementId, filePath }` | the created submission |

```json
{
  "id": 21, "title": "Project proposal", "description": "...",
  "dueDate": "2026-11-28T23:59:00",
  "meetingTitle": "Graduation project kickoff", "courseName": "Graduation Project",
  "staffName": "Dr. Sara Ali",
  "submission": {
    "id": 301, "status": "Submitted", "submissionDate": "2026-11-25T20:14:00",
    "filePath": "https://...", "grade": null, "feedback": null
  }
}
```

Submission `status`: `Pending` | `Submitted` | `Approved` | `Rejected` | `Late`

## Feedback

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/feedback/my` | | `[{ id, staffId, staffName, rating, comments, createdAt }]` |
| POST | `/feedback` | `{ staffId, rating, comments }` | the created feedback |

## Announcements

| Method | Endpoint | Returns |
|---|---|---|
| GET | `/announcements` | `[{ id, title, content, publishedAt, departmentName, publisherName }]` |
