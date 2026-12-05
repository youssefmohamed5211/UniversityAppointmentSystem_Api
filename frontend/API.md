# API contract

Every endpoint the frontend calls, and the JSON it expects. If the backend
returns different property names, that's fine: fix the mapper in the matching
`js/api/*.js` file (see HOW-TO-CONNECT.md).

**Rules for all endpoints**
- Base URL: `https://localhost:<port>/api`
- Every request except login sends `Authorization: Bearer <token>`.
- "my" / "staff" endpoints work out **who** from the token, never from the URL.
- JSON property names are camelCase (ASP.NET default). Enums are sent as strings.
- Dates: `"2026-11-30T10:00:00"`. Times of day: `"10:00:00"`.
- Create returns the created object (201 or 200). Update returns the updated object or 204. Delete returns 204.
- Errors: 400 with a message or the standard validation `{ errors: {...} }` object.

---

## Auth

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| POST | `/Authentication/login` | `{ email, password }` | `{ userId, email, userName, role: ["Admin"], token }` |

`js/api/auth.js` turns the role `Admin` into `Administrator` (`Staff` and `Student` stay the same).
A refused login answers 400 with `[{ code, message, errorType }]`, where the readable reason is in `code`.

---

## Admin (role: Administrator)

### Departments · `js/api/departments.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/department` | |
| POST | `/department` | `{ deptName, code, description }` |
| PUT | `/department/{id}` | `{ id, deptName, code, description }` (**not in the backend yet**) |
| DELETE | `/department/{id}` | |

Item: `{ id, deptName, code, description }`. The Departments page gets each department's offices and courses from `/office` and `/course` by `departmentId`.

How the real backend answers today (differs from the general rules above):
- GET returns `{ isSuccess, errors, value, data }` with the list in `data`.
- POST and DELETE return `{ isSuccess, errors }` and no object.
- A failed request returns `[{ code, message, errorType }]`: 404 not found, 409 duplicate code or department in use.

### Offices · `js/api/offices.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/office` | optional query: `departmentId`, `isActive`, `search` |
| POST | `/office` | `{ number, location, capacity, description, isActive, departmentId }` |
| PUT | `/office/{id}` | same as POST |
| DELETE | `/office/{id}` | |

How the real backend answers: GET returns the plain list. Add, edit and delete return no object.
A failed request returns `[{ code, message, errorType }]`: 404 not found, 409 duplicate number or office in use.

Item: `{ id, number, location, capacity, description, isActive, departmentId, departmentName }`

### Courses · `js/api/courses.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/course` | optional query: `departmentId`, `isActive`, `level`, `search` |
| POST | `/course` | `{ name, code, creditHours, level, maxCapacity, departmentId }` (starts active) |
| PATCH | `/course/{id}/status` | none; switches active / inactive and returns the new state |
| PUT | `/course/{id}` | same as POST + `id` (**not in the backend yet**) |
| DELETE | `/course/{id}` | |

Item: `{ id, name, code, creditHours, level, maxCapacity, isActive, departmentId, departmentName }`

### Users · `js/api/users.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/users` | |
| POST | `/users` | see below (`password` required) |
| PUT | `/users/{id}` | see below (`password` only if changing it) |
| DELETE | `/users/{id}` | |

Body: `{ firstName, lastName, email, password?, userType, isActive }` plus
- Staff: `{ staffRole, phone, officeId }` (`staffRole`: `Professor` / `TeachingAssistant` / `Advisor` / `Employee`)
- Student: `{ academicLevel, nationality, gpa }`

Item: the same fields + `{ id, createdAt, officeNumber }` (no password).

### Announcements · `js/api/announcements.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/announcements` | (also used by every role) |
| POST | `/announcements` | `{ title, content, departmentId, officeId?, publishedAt, expiredAt? }` (publisher = logged-in user) |
| PUT | `/announcements/{id}` | same + `id` |
| DELETE | `/announcements/{id}` | |

Item: `{ id, title, content, publishedAt, expiredAt, departmentId, departmentName, officeId, officeNumber, publisherName }`

---

## Student (role: Student)

| Method | Endpoint | Body | Returns |
|---|---|---|---|
| GET | `/staff` | | `[{ id, name, role, departmentName, officeNumber, bio }]` |
| GET | `/timeslots?staffId=1` | | time slots (see Staff) |
| GET | `/appointments/my` | | appointments (below) |
| POST | `/appointments` | `{ staffId, timeSlotId, appointmentDate }` | created appointment (status `Pending`) |
| PUT | `/appointments/{id}/cancel` | | |
| GET | `/meetings/my` | | meetings the student is invited to |
| GET | `/requirements/my` | | requirements + the student's own submission (below) |
| POST | `/submissions` | `{ requirementId, filePath }` | created submission |
| GET | `/feedback/my` | | `[{ id, staffId, staffName, rating, comments, createdAt }]` |
| POST | `/feedback` | `{ staffId, rating, comments }` | created feedback |

Appointment: `{ id, appointmentDate, startTime, endTime, status, staffId, staffName, officeNumber, officeLocation }`
(`status`: `Pending` / `Approved` / `Cancelled`)

Meeting: `{ id, title, description, startTime, endTime, status, onlineLink, staffName, officeNumber, courseName, requirementsCount }`
(`status`: `Scheduled` / `Completed` / `Cancelled`)

Requirement (student view):
```json
{ "id": 21, "title": "...", "description": "...", "dueDate": "...",
  "meetingTitle": "...", "courseName": "...", "staffName": "...",
  "submission": null | { "id", "status", "submissionDate", "filePath", "grade", "feedback" } }
```
Submission `status`: `Pending` / `Submitted` / `Approved` / `Rejected` / `Late`

---

## Staff (role: Staff)

### Time slots · `js/api/timeslots.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/timeslots/my` | |
| POST | `/timeslots` | `{ day, startTime, endTime, maxCapacity, officeId, isActive }` (staff = logged-in user) |
| PUT | `/timeslots/{id}` | same + `id` |
| DELETE | `/timeslots/{id}` | |

Slot: `{ id, staffId, day, startTime, endTime, officeId, officeNumber, maxCapacity, booked, isActive }`
(`day`: `"Sunday"`…`"Saturday"`; `booked` = non-cancelled appointments on the next date of that slot)

### Appointments · `js/api/appointments.js`
| Method | Endpoint | Returns |
|---|---|---|
| GET | `/appointments/staff` | `[{ id, appointmentDate, startTime, endTime, status, studentId, studentName, academicLevel, officeNumber }]` |
| PUT | `/appointments/{id}/approve` | |
| PUT | `/appointments/{id}/cancel` | (also used to decline a request) |

### Meetings · `js/api/meetings.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/meetings/staff` | |
| POST | `/meetings` | `{ title, description, startTime, endTime, onlineLink?, officeId?, courseId?, attendeeIds: [studentId…] }` |
| PUT | `/meetings/{id}` | same + `id` |
| PUT | `/meetings/{id}/cancel` | |

Meeting (staff view): `{ id, title, description, startTime, endTime, status, onlineLink, officeId, officeNumber, courseId, courseName, attendeeIds, requirementsCount }`
(The backend turns `attendeeIds` into `MeetingAttendee` rows.)

| Method | Endpoint | Returns |
|---|---|---|
| GET | `/students` | `[{ id, firstName, lastName, academicLevel }]` (to pick attendees) |

### Requirements · `js/api/requirements.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/requirements?meetingId=11` | |
| POST | `/requirements` | `{ title, description, dueDate, meetingId }` |
| DELETE | `/requirements/{id}` | |

Requirement: `{ id, title, description, dueDate, meetingId }`

### Submissions · `js/api/submissions.js`
| Method | Endpoint | Body |
|---|---|---|
| GET | `/submissions/staff` | |
| PUT | `/submissions/{id}/grade` | `{ grade, status, feedback }` |

Submission: `{ id, studentId, studentName, requirementId, requirementTitle, courseName, dueDate, submissionDate, filePath, status, grade, feedback }`

### Feedback · `js/api/feedback.js`
| Method | Endpoint | Returns |
|---|---|---|
| GET | `/feedback/staff` | `[{ id, studentName, rating, comments, createdAt }]` |

---

## Every role

### Notifications · `js/api/notifications.js`
| Method | Endpoint | Returns |
|---|---|---|
| GET | `/notifications/my` | `[{ id, title, message, isRead, createdAt }]` |
| PUT | `/notifications/{id}/read` | |
| PUT | `/notifications/read-all` | |

### Profile · `js/api/profile.js`
| Method | Endpoint | Body / Returns |
|---|---|---|
| GET | `/profile` | the logged-in user: `{ id, firstName, lastName, email, photo, createdAt, ... }` + Student fields `{ academicLevel, nationality, gpa, dateOfBirth }` or Staff fields `{ phone, bio, officeNumber, departmentName }` |
| PUT | `/profile` | `{ firstName, lastName }` (+ `phone, bio` for staff) |
| PUT | `/profile/password` | `{ currentPassword, newPassword }` |
