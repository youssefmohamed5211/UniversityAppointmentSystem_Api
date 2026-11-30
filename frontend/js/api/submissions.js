import { api } from "./client.js";

// backend → page: a student's submission, as the staff member sees it
export const toSubmission = (s) => ({
  id: s.id,
  studentId: s.studentId,
  studentName: s.studentName ?? (s.student ? `${s.student.firstName} ${s.student.lastName}` : ""),
  requirementId: s.requirementId,
  requirementTitle: s.requirementTitle ?? s.requirement?.title ?? "",
  courseName: s.courseName ?? "",
  dueDate: s.dueDate ?? s.requirement?.dueDate,
  submissionDate: s.submissionDate,
  filePath: s.filePath,
  status: s.status, // "Pending" | "Submitted" | "Approved" | "Rejected" | "Late"
  grade: s.grade ?? null,
  feedback: s.feedback ?? null,
});

// Submissions for the logged-in staff member's requirements
export const getStaffSubmissions = async () => (await api("/submissions/staff")).map(toSubmission);

// { grade, status, feedback }
export const gradeSubmission = (id, data) => api(`/submissions/${id}/grade`, { method: "PUT", body: data });
