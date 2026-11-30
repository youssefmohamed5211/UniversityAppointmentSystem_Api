// =====================================================================
//  ALL fake data for the whole frontend, in one file.
//
//  Each key is an endpoint URL; its value is what the backend would return.
//  Property names here follow the BACKEND (C# entities in camelCase), and the
//  mapper in each js/api/*.js file converts them for the pages, exactly like
//  it will with the real API.
//
//  When the whole backend is connected (USE_MOCK = false), delete this file
//  and the `import { MOCK }` line in js/api/client.js.
// =====================================================================

// Dates are relative to today, so the data never goes stale.
//   day(0, "14:00") = today 2 PM,  day(-3) = 3 days ago 10 AM,  day(5, "09:30") = in 5 days
function day(offset, time = "10:00") {
  const d = new Date();
  d.setDate(d.getDate() + offset);
  const [h, m] = time.split(":").map(Number);
  d.setHours(h, m, 0, 0);
  const p = (n) => String(n).padStart(2, "0");
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}T${p(h)}:${p(m)}:00`;
}

export const MOCK = {
  // ===================================================================
  //  ADMIN
  // ===================================================================
  "/departments": [
    { id: 1, deptName: "Computer Science", code: "CS", description: "Algorithms, databases, AI and the theory of computing.", coursesCount: 3, officesCount: 2 },
    { id: 2, deptName: "Software Engineering", code: "SE", description: "Building reliable software: design, testing and project management.", coursesCount: 3, officesCount: 2 },
    { id: 3, deptName: "Information Systems", code: "IS", description: "Data, business processes and how organizations use information.", coursesCount: 2, officesCount: 2 },
  ],

  "/offices": [
    { id: 1, number: "B-204", location: "Building B, 2nd floor", capacity: 4, description: "Dr. Sara Ali's office", isActive: true, departmentId: 1, departmentName: "Computer Science" },
    { id: 2, number: "A-110", location: "Building A, ground floor", capacity: 3, description: "Shared professors' office", isActive: true, departmentId: 2, departmentName: "Software Engineering" },
    { id: 3, number: "B-301", location: "Building B, 3rd floor", capacity: 6, description: "Academic advising room", isActive: true, departmentId: 1, departmentName: "Computer Science" },
    { id: 4, number: "C-015", location: "Building C, basement lab", capacity: 30, description: "Software lab", isActive: true, departmentId: 2, departmentName: "Software Engineering" },
    { id: 5, number: "A-208", location: "Building A, 2nd floor", capacity: 3, description: "", isActive: true, departmentId: 3, departmentName: "Information Systems" },
    { id: 6, number: "C-022", location: "Building C, ground floor", capacity: 20, description: "TA room (under renovation)", isActive: false, departmentId: 3, departmentName: "Information Systems" },
  ],

  "/courses": [
    { id: 1, name: "Database Systems", code: "CS301", creditHours: 3, level: "Level 3", maxCapacity: 120, isActive: true, departmentId: 1, departmentName: "Computer Science" },
    { id: 2, name: "Algorithms", code: "CS202", creditHours: 3, level: "Level 2", maxCapacity: 150, isActive: true, departmentId: 1, departmentName: "Computer Science" },
    { id: 3, name: "Graduation Project", code: "CS499", creditHours: 6, level: "Level 4", maxCapacity: 80, isActive: true, departmentId: 1, departmentName: "Computer Science" },
    { id: 4, name: "Software Engineering", code: "SE301", creditHours: 3, level: "Level 3", maxCapacity: 100, isActive: true, departmentId: 2, departmentName: "Software Engineering" },
    { id: 5, name: "Web Development", code: "SE210", creditHours: 3, level: "Level 2", maxCapacity: 90, isActive: true, departmentId: 2, departmentName: "Software Engineering" },
    { id: 6, name: "Mobile Apps", code: "SE320", creditHours: 2, level: "Level 3", maxCapacity: 60, isActive: false, departmentId: 2, departmentName: "Software Engineering" },
    { id: 7, name: "Data Mining", code: "IS401", creditHours: 3, level: "Level 4", maxCapacity: 70, isActive: true, departmentId: 3, departmentName: "Information Systems" },
    { id: 8, name: "Data Structures", code: "IS201", creditHours: 3, level: "Level 2", maxCapacity: 140, isActive: true, departmentId: 3, departmentName: "Information Systems" },
  ],

  "/users": [
    { id: 1, firstName: "Sara", lastName: "Ali", email: "sara.ali@uni.edu", userType: "Staff", isActive: true, createdAt: day(-300), staffRole: "Professor", phone: "01001234567", officeId: 1, officeNumber: "B-204" },
    { id: 2, firstName: "Omar", lastName: "Hassan", email: "omar.hassan@uni.edu", userType: "Staff", isActive: true, createdAt: day(-280), staffRole: "Professor", phone: "01002345678", officeId: 2, officeNumber: "A-110" },
    { id: 3, firstName: "Khaled", lastName: "Nabil", email: "khaled.nabil@uni.edu", userType: "Staff", isActive: true, createdAt: day(-250), staffRole: "Advisor", phone: "01003456789", officeId: 3, officeNumber: "B-301" },
    { id: 4, firstName: "Mona", lastName: "Farid", email: "mona.farid@uni.edu", userType: "Staff", isActive: true, createdAt: day(-200), staffRole: "TeachingAssistant", phone: "01004567890", officeId: 4, officeNumber: "C-015" },
    { id: 5, firstName: "Youssef", lastName: "Adel", email: "youssef.adel@uni.edu", userType: "Staff", isActive: true, createdAt: day(-190), staffRole: "Professor", phone: "01005678901", officeId: 5, officeNumber: "A-208" },
    { id: 6, firstName: "Nour", lastName: "Samir", email: "nour.samir@uni.edu", userType: "Staff", isActive: false, createdAt: day(-90), staffRole: "TeachingAssistant", phone: "01006789012", officeId: 6, officeNumber: "C-022" },
    { id: 7, firstName: "Karim", lastName: "Mohamed", email: "karim@uni.edu", userType: "Student", isActive: true, createdAt: day(-60), academicLevel: "Level 4", nationality: "Egyptian", gpa: 3.4 },
    { id: 8, firstName: "Mariam", lastName: "Tarek", email: "mariam.tarek@uni.edu", userType: "Student", isActive: true, createdAt: day(-58), academicLevel: "Level 4", nationality: "Egyptian", gpa: 3.8 },
    { id: 9, firstName: "Ahmed", lastName: "Fathy", email: "ahmed.fathy@uni.edu", userType: "Student", isActive: true, createdAt: day(-40), academicLevel: "Level 3", nationality: "Egyptian", gpa: 2.9 },
    { id: 10, firstName: "Layla", lastName: "Hassan", email: "layla.hassan@uni.edu", userType: "Student", isActive: true, createdAt: day(-20), academicLevel: "Level 3", nationality: "Jordanian", gpa: 3.1 },
    { id: 11, firstName: "Abdelrahman", lastName: "Said", email: "abdelrahman.said@uni.edu", userType: "Student", isActive: true, createdAt: day(-5), academicLevel: "Level 2", nationality: "Egyptian", gpa: 3.5 },
    { id: 12, firstName: "Youssef", lastName: "Mahmoud", email: "youssef.mahmoud@uni.edu", userType: "Student", isActive: false, createdAt: day(-3), academicLevel: "Level 1", nationality: "Egyptian", gpa: 0 },
    { id: 13, firstName: "Admin", lastName: "Office", email: "admin@uni.edu", userType: "Administrator", isActive: true, createdAt: day(-400) },
  ],

  "/announcements": [
    { id: 5, title: "Office hours moved this week", content: "Dr. Sara Ali's Tuesday office hours move to 1:00 PM in room B-204 this week only.", publishedAt: day(-1, "09:00"), expiredAt: day(6, "23:59"), departmentId: 1, departmentName: "Computer Science", officeId: 1, officeNumber: "B-204", publisherName: "Dr. Sara Ali" },
    { id: 4, title: "Graduation project teams deadline", content: "All teams must be registered by the end of next week. Unregistered students will be assigned randomly.", publishedAt: day(-3, "10:30"), expiredAt: day(8, "23:59"), departmentId: 1, departmentName: "Computer Science", officeId: null, officeNumber: null, publisherName: "Admin Office" },
    { id: 3, title: "New lab hours", content: "Lab C-015 is now open until 6:00 PM on Mondays and Wednesdays.", publishedAt: day(-6, "14:00"), expiredAt: null, departmentId: 2, departmentName: "Software Engineering", officeId: 4, officeNumber: "C-015", publisherName: "Eng. Mona Farid" },
    { id: 2, title: "Midterm results are out", content: "Check your portal for Data Structures midterm results.", publishedAt: day(-15, "12:00"), expiredAt: day(-2, "23:59"), departmentId: 3, departmentName: "Information Systems", officeId: null, officeNumber: null, publisherName: "Admin Office" },
  ],

  // ===================================================================
  //  STUDENT
  // ===================================================================
  "/staff": [
    { id: 1, name: "Dr. Sara Ali", role: "Professor", departmentName: "Computer Science", officeNumber: "B-204", bio: "Databases and information systems. Ask me about your graduation project or SQL." },
    { id: 2, name: "Dr. Omar Hassan", role: "Professor", departmentName: "Software Engineering", officeNumber: "A-110", bio: "Software architecture, design patterns and clean code reviews." },
    { id: 3, name: "Prof. Khaled Nabil", role: "Advisor", departmentName: "Computer Science", officeNumber: "B-301", bio: "Academic advising: course registration, credit hours and study plans." },
    { id: 4, name: "Eng. Mona Farid", role: "TeachingAssistant", departmentName: "Software Engineering", officeNumber: "C-015", bio: "Lab sessions for Web Development and Mobile Apps. Bring your code." },
    { id: 5, name: "Dr. Youssef Adel", role: "Professor", departmentName: "Information Systems", officeNumber: "A-208", bio: "Data mining and machine learning. Office hours for project ideas." },
    { id: 6, name: "Eng. Nour Samir", role: "TeachingAssistant", departmentName: "Information Systems", officeNumber: "C-022", bio: "Help with assignments and lab tasks for Data Structures." },
  ],

  "/timeslots": [
    { id: 1, staffId: 1, day: "Sunday", startTime: "10:00:00", endTime: "10:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 1, isActive: true },
    { id: 2, staffId: 1, day: "Sunday", startTime: "10:30:00", endTime: "11:00:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 3, isActive: true },
    { id: 3, staffId: 1, day: "Sunday", startTime: "11:00:00", endTime: "11:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 0, isActive: true },
    { id: 4, staffId: 1, day: "Tuesday", startTime: "12:00:00", endTime: "12:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 0, isActive: true },
    { id: 5, staffId: 1, day: "Tuesday", startTime: "12:30:00", endTime: "13:00:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 1, isActive: true },
    { id: 6, staffId: 1, day: "Wednesday", startTime: "09:00:00", endTime: "09:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 0, isActive: false },
    { id: 7, staffId: 2, day: "Monday", startTime: "12:00:00", endTime: "12:30:00", officeId: 2, officeNumber: "A-110", maxCapacity: 2, booked: 1, isActive: true },
    { id: 8, staffId: 2, day: "Monday", startTime: "12:30:00", endTime: "13:00:00", officeId: 2, officeNumber: "A-110", maxCapacity: 2, booked: 0, isActive: true },
    { id: 9, staffId: 2, day: "Thursday", startTime: "15:00:00", endTime: "15:30:00", officeId: 2, officeNumber: "A-110", maxCapacity: 2, booked: 0, isActive: true },
    { id: 10, staffId: 3, day: "Sunday", startTime: "09:00:00", endTime: "09:30:00", officeId: 3, officeNumber: "B-301", maxCapacity: 4, booked: 2, isActive: true },
    { id: 11, staffId: 3, day: "Wednesday", startTime: "11:00:00", endTime: "11:30:00", officeId: 3, officeNumber: "B-301", maxCapacity: 4, booked: 4, isActive: true },
    { id: 12, staffId: 3, day: "Wednesday", startTime: "11:30:00", endTime: "12:00:00", officeId: 3, officeNumber: "B-301", maxCapacity: 4, booked: 0, isActive: true },
    { id: 13, staffId: 4, day: "Monday", startTime: "14:00:00", endTime: "14:30:00", officeId: 4, officeNumber: "C-015", maxCapacity: 5, booked: 2, isActive: true },
    { id: 14, staffId: 4, day: "Wednesday", startTime: "14:00:00", endTime: "14:30:00", officeId: 4, officeNumber: "C-015", maxCapacity: 5, booked: 1, isActive: true },
    { id: 15, staffId: 4, day: "Wednesday", startTime: "14:30:00", endTime: "15:00:00", officeId: 4, officeNumber: "C-015", maxCapacity: 5, booked: 0, isActive: true },
    { id: 16, staffId: 5, day: "Tuesday", startTime: "10:00:00", endTime: "10:30:00", officeId: 5, officeNumber: "A-208", maxCapacity: 2, booked: 0, isActive: true },
    { id: 17, staffId: 5, day: "Thursday", startTime: "10:00:00", endTime: "10:30:00", officeId: 5, officeNumber: "A-208", maxCapacity: 2, booked: 2, isActive: true },
    { id: 18, staffId: 6, day: "Sunday", startTime: "13:00:00", endTime: "13:30:00", officeId: 6, officeNumber: "C-022", maxCapacity: 4, booked: 1, isActive: true },
  ],

  "/appointments/my": [
    { id: 101, appointmentDate: day(2, "10:00"), startTime: "10:00:00", endTime: "10:30:00", status: "Approved", staffId: 1, staffName: "Dr. Sara Ali", officeNumber: "B-204", officeLocation: "Building B, 2nd floor" },
    { id: 102, appointmentDate: day(4, "12:00"), startTime: "12:00:00", endTime: "12:30:00", status: "Pending", staffId: 2, staffName: "Dr. Omar Hassan", officeNumber: "A-110", officeLocation: "Building A, ground floor" },
    { id: 103, appointmentDate: day(6, "14:00"), startTime: "14:00:00", endTime: "14:30:00", status: "Pending", staffId: 4, staffName: "Eng. Mona Farid", officeNumber: "C-015", officeLocation: "Building C, basement lab" },
    { id: 98, appointmentDate: day(-7, "11:00"), startTime: "11:00:00", endTime: "11:30:00", status: "Approved", staffId: 1, staffName: "Dr. Sara Ali", officeNumber: "B-204", officeLocation: "Building B, 2nd floor" },
    { id: 95, appointmentDate: day(-14, "09:00"), startTime: "09:00:00", endTime: "09:30:00", status: "Approved", staffId: 3, staffName: "Prof. Khaled Nabil", officeNumber: "B-301", officeLocation: "Building B, 3rd floor" },
    { id: 97, appointmentDate: day(-2, "13:00"), startTime: "13:00:00", endTime: "13:30:00", status: "Cancelled", staffId: 2, staffName: "Dr. Omar Hassan", officeNumber: "A-110", officeLocation: "Building A, ground floor" },
  ],

  "/meetings/my": [
    { id: 11, title: "Graduation project kickoff", description: "Introduce the project timeline, form teams and agree on the first deliverables.", startTime: day(1, "11:00"), endTime: day(1, "12:00"), status: "Scheduled", onlineLink: null, staffName: "Dr. Sara Ali", officeNumber: "B-204", courseName: "Graduation Project", requirementsCount: 2 },
    { id: 12, title: "Design patterns Q&A", description: "Open questions before the midterm. Prepare your questions in advance.", startTime: day(3, "13:00"), endTime: day(3, "14:00"), status: "Scheduled", onlineLink: "https://meet.google.com/abc-defg-hij", staffName: "Dr. Omar Hassan", officeNumber: null, courseName: "Software Engineering", requirementsCount: 1 },
    { id: 13, title: "Lab: REST APIs with ASP.NET Core", description: "Hands-on lab. Bring your laptop with the .NET SDK installed.", startTime: day(7, "10:00"), endTime: day(7, "12:00"), status: "Scheduled", onlineLink: null, staffName: "Eng. Mona Farid", officeNumber: "C-015", courseName: "Web Development", requirementsCount: 0 },
    { id: 9, title: "Database schema review", description: "Each team presented their ERD and got feedback.", startTime: day(-12, "11:00"), endTime: day(-12, "12:00"), status: "Completed", onlineLink: null, staffName: "Dr. Sara Ali", officeNumber: "B-204", courseName: "Database Systems", requirementsCount: 1 },
    { id: 8, title: "Study plan advising", description: "Cancelled. Will be rescheduled next week.", startTime: day(-7, "09:00"), endTime: day(-7, "09:30"), status: "Cancelled", onlineLink: null, staffName: "Prof. Khaled Nabil", officeNumber: "B-301", courseName: null, requirementsCount: 0 },
  ],

  "/requirements/my": [
    { id: 21, title: "Project proposal", description: "2-page proposal: problem, objectives, tools and a rough timeline.", dueDate: day(2, "23:59"), meetingTitle: "Graduation project kickoff", courseName: "Graduation Project", staffName: "Dr. Sara Ali", submission: null },
    { id: 22, title: "Team members form", description: "Names and IDs of all team members, plus the team leader.", dueDate: day(8, "23:59"), meetingTitle: "Graduation project kickoff", courseName: "Graduation Project", staffName: "Dr. Sara Ali", submission: null },
    { id: 23, title: "Observer pattern example", description: "Implement the Observer pattern in C# with a short README explaining it.", dueDate: day(5, "23:59"), meetingTitle: "Design patterns Q&A", courseName: "Software Engineering", staffName: "Dr. Omar Hassan",
      submission: { id: 301, status: "Submitted", submissionDate: day(-1, "20:14"), filePath: "https://drive.google.com/file/d/observer-example", grade: null, feedback: null } },
    { id: 19, title: "Final ERD", description: "Updated ERD after the review meeting.", dueDate: day(-9, "23:59"), meetingTitle: "Database schema review", courseName: "Database Systems", staffName: "Dr. Sara Ali",
      submission: { id: 280, status: "Approved", submissionDate: day(-10, "18:40"), filePath: "https://drive.google.com/file/d/final-erd", grade: 92, feedback: "Clean relationships. Add an index on Email and you're done." } },
    { id: 17, title: "Normalization exercise", description: "Normalize the given table to 3NF and explain each step.", dueDate: day(-14, "23:59"), meetingTitle: "Database schema review", courseName: "Database Systems", staffName: "Dr. Sara Ali",
      submission: { id: 265, status: "Late", submissionDate: day(-13, "09:05"), filePath: "https://drive.google.com/file/d/normalization", grade: 70, feedback: "Correct, but submitted one day late." } },
  ],

  "/feedback/my": [
    { id: 41, staffId: 1, staffName: "Dr. Sara Ali", rating: 5, comments: "Explained the ERD mistakes clearly and gave practical tips.", createdAt: day(-7, "12:10") },
    { id: 37, staffId: 3, staffName: "Prof. Khaled Nabil", rating: 4, comments: "Helpful advising session, although it started 10 minutes late.", createdAt: day(-14, "10:05") },
  ],

  // ===================================================================
  //  STAFF (the fake logged-in staff member is Dr. Sara Ali, id 1)
  // ===================================================================
  "/timeslots/my": [
    { id: 1, staffId: 1, day: "Sunday", startTime: "10:00:00", endTime: "10:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 1, isActive: true },
    { id: 2, staffId: 1, day: "Sunday", startTime: "10:30:00", endTime: "11:00:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 3, isActive: true },
    { id: 3, staffId: 1, day: "Sunday", startTime: "11:00:00", endTime: "11:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 3, booked: 0, isActive: true },
    { id: 4, staffId: 1, day: "Tuesday", startTime: "12:00:00", endTime: "12:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 0, isActive: true },
    { id: 5, staffId: 1, day: "Tuesday", startTime: "12:30:00", endTime: "13:00:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 1, isActive: true },
    { id: 6, staffId: 1, day: "Wednesday", startTime: "09:00:00", endTime: "09:30:00", officeId: 1, officeNumber: "B-204", maxCapacity: 2, booked: 0, isActive: false },
  ],

  "/appointments/staff": [
    { id: 201, appointmentDate: day(0, "16:00"), startTime: "16:00:00", endTime: "16:30:00", status: "Approved", studentId: 8, studentName: "Mariam Tarek", academicLevel: "Level 4", officeNumber: "B-204" },
    { id: 202, appointmentDate: day(0, "16:30"), startTime: "16:30:00", endTime: "17:00:00", status: "Approved", studentId: 9, studentName: "Ahmed Fathy", academicLevel: "Level 3", officeNumber: "B-204" },
    { id: 101, appointmentDate: day(2, "10:00"), startTime: "10:00:00", endTime: "10:30:00", status: "Approved", studentId: 7, studentName: "Karim Mohamed", academicLevel: "Level 4", officeNumber: "B-204" },
    { id: 203, appointmentDate: day(2, "10:30"), startTime: "10:30:00", endTime: "11:00:00", status: "Pending", studentId: 10, studentName: "Layla Hassan", academicLevel: "Level 3", officeNumber: "B-204" },
    { id: 204, appointmentDate: day(4, "12:00"), startTime: "12:00:00", endTime: "12:30:00", status: "Pending", studentId: 11, studentName: "Abdelrahman Said", academicLevel: "Level 2", officeNumber: "B-204" },
    { id: 205, appointmentDate: day(4, "12:30"), startTime: "12:30:00", endTime: "13:00:00", status: "Pending", studentId: 8, studentName: "Mariam Tarek", academicLevel: "Level 4", officeNumber: "B-204" },
    { id: 98, appointmentDate: day(-7, "11:00"), startTime: "11:00:00", endTime: "11:30:00", status: "Approved", studentId: 7, studentName: "Karim Mohamed", academicLevel: "Level 4", officeNumber: "B-204" },
    { id: 190, appointmentDate: day(-5, "10:00"), startTime: "10:00:00", endTime: "10:30:00", status: "Approved", studentId: 9, studentName: "Ahmed Fathy", academicLevel: "Level 3", officeNumber: "B-204" },
    { id: 188, appointmentDate: day(-3, "12:00"), startTime: "12:00:00", endTime: "12:30:00", status: "Cancelled", studentId: 10, studentName: "Layla Hassan", academicLevel: "Level 3", officeNumber: "B-204" },
  ],

  "/meetings/staff": [
    { id: 11, title: "Graduation project kickoff", description: "Introduce the project timeline, form teams and agree on the first deliverables.", startTime: day(1, "11:00"), endTime: day(1, "12:00"), status: "Scheduled", onlineLink: null, officeId: 1, officeNumber: "B-204", courseId: 3, courseName: "Graduation Project", attendeeIds: [7, 8, 9, 10], requirementsCount: 2 },
    { id: 14, title: "Database office hours (group)", description: "Bring your SQL questions before the final exam.", startTime: day(5, "13:00"), endTime: day(5, "14:00"), status: "Scheduled", onlineLink: "https://meet.google.com/xyz-abcd-efg", officeId: null, officeNumber: null, courseId: 1, courseName: "Database Systems", attendeeIds: [7, 9, 11], requirementsCount: 0 },
    { id: 9, title: "Database schema review", description: "Each team presented their ERD and got feedback.", startTime: day(-12, "11:00"), endTime: day(-12, "12:00"), status: "Completed", onlineLink: null, officeId: 1, officeNumber: "B-204", courseId: 1, courseName: "Database Systems", attendeeIds: [7, 8, 9], requirementsCount: 2 },
  ],

  "/requirements": [
    { id: 21, title: "Project proposal", description: "2-page proposal: problem, objectives, tools and a rough timeline.", dueDate: day(2, "23:59"), meetingId: 11 },
    { id: 22, title: "Team members form", description: "Names and IDs of all team members, plus the team leader.", dueDate: day(8, "23:59"), meetingId: 11 },
    { id: 19, title: "Final ERD", description: "Updated ERD after the review meeting.", dueDate: day(-9, "23:59"), meetingId: 9 },
    { id: 17, title: "Normalization exercise", description: "Normalize the given table to 3NF and explain each step.", dueDate: day(-14, "23:59"), meetingId: 9 },
  ],

  "/submissions/staff": [
    { id: 310, studentId: 8, studentName: "Mariam Tarek", requirementId: 21, requirementTitle: "Project proposal", courseName: "Graduation Project", dueDate: day(2, "23:59"), submissionDate: day(-1, "21:30"), filePath: "https://drive.google.com/file/d/mariam-proposal", status: "Submitted", grade: null, feedback: null },
    { id: 311, studentId: 9, studentName: "Ahmed Fathy", requirementId: 21, requirementTitle: "Project proposal", courseName: "Graduation Project", dueDate: day(2, "23:59"), submissionDate: day(0, "08:15"), filePath: "https://drive.google.com/file/d/ahmed-proposal", status: "Submitted", grade: null, feedback: null },
    { id: 305, studentId: 10, studentName: "Layla Hassan", requirementId: 19, requirementTitle: "Final ERD", courseName: "Database Systems", dueDate: day(-9, "23:59"), submissionDate: day(-8, "10:00"), filePath: "https://drive.google.com/file/d/layla-erd", status: "Submitted", grade: null, feedback: null },
    { id: 280, studentId: 7, studentName: "Karim Mohamed", requirementId: 19, requirementTitle: "Final ERD", courseName: "Database Systems", dueDate: day(-9, "23:59"), submissionDate: day(-10, "18:40"), filePath: "https://drive.google.com/file/d/final-erd", status: "Approved", grade: 92, feedback: "Clean relationships. Add an index on Email and you're done." },
    { id: 265, studentId: 7, studentName: "Karim Mohamed", requirementId: 17, requirementTitle: "Normalization exercise", courseName: "Database Systems", dueDate: day(-14, "23:59"), submissionDate: day(-13, "09:05"), filePath: "https://drive.google.com/file/d/normalization", status: "Late", grade: 70, feedback: "Correct, but submitted one day late." },
  ],

  "/feedback/staff": [
    { id: 41, studentName: "Karim Mohamed", rating: 5, comments: "Explained the ERD mistakes clearly and gave practical tips.", createdAt: day(-7, "12:10") },
    { id: 39, studentName: "Ahmed Fathy", rating: 4, comments: "Very helpful, but the office was crowded.", createdAt: day(-5, "11:00") },
    { id: 35, studentName: "Mariam Tarek", rating: 5, comments: "", createdAt: day(-20, "15:20") },
  ],

  // Students a staff member can invite to a meeting
  "/students": [
    { id: 7, firstName: "Karim", lastName: "Mohamed", academicLevel: "Level 4" },
    { id: 8, firstName: "Mariam", lastName: "Tarek", academicLevel: "Level 4" },
    { id: 9, firstName: "Ahmed", lastName: "Fathy", academicLevel: "Level 3" },
    { id: 10, firstName: "Layla", lastName: "Hassan", academicLevel: "Level 3" },
    { id: 11, firstName: "Abdelrahman", lastName: "Said", academicLevel: "Level 2" },
  ],

  // ===================================================================
  //  SHARED (every role)
  // ===================================================================
  "/notifications/my": [
    { id: 61, title: "Appointment approved", message: "Dr. Sara Ali approved your appointment for the next session.", isRead: false, createdAt: day(0, "09:12") },
    { id: 60, title: "New requirement", message: "\"Project proposal\" was added to Graduation project kickoff. It's due in 2 days.", isRead: false, createdAt: day(-1, "15:40") },
    { id: 59, title: "Submission graded", message: "Your \"Final ERD\" got 92/100.", isRead: true, createdAt: day(-8, "10:00") },
    { id: 58, title: "Meeting cancelled", message: "Study plan advising was cancelled. It will be rescheduled.", isRead: true, createdAt: day(-8, "08:30") },
  ],

  // The logged-in user. The fake data has one profile per role, so each demo
  // account sees its own (the real backend just returns the current user).
  "/profile": {
    Student: {
      id: 7, firstName: "Karim", lastName: "Mohamed", email: "karim@uni.edu", photo: null, createdAt: day(-60),
      academicLevel: "Level 4", nationality: "Egyptian", gpa: 3.4, dateOfBirth: "2003-05-14T00:00:00",
    },
    Staff: {
      id: 1, firstName: "Sara", lastName: "Ali", email: "sara.ali@uni.edu", photo: null, createdAt: day(-300),
      phone: "01001234567", bio: "Databases and information systems. Ask me about your graduation project or SQL.",
      officeNumber: "B-204", departmentName: "Computer Science",
    },
    Administrator: {
      id: 13, firstName: "Admin", lastName: "Office", email: "admin@uni.edu", photo: null, createdAt: day(-400),
    },
  },
};
