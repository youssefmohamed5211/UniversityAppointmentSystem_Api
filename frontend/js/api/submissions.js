import { api } from "./client.js";
import { getRequirementsWithMeeting } from "./requirements.js";

// Submissions for the logged-in staff member's requirements.
// The API lists them one requirement at a time.
export async function getStaffSubmissions() {
  const requirements = await getRequirementsWithMeeting();
  const lists = await Promise.all(
    requirements.map(async (r) =>
      (await api(`/submission/requirement/${r.id}`)).map((s) => ({
        id: s.id,
        studentId: s.studentId,
        studentName: s.studentName ?? "",
        requirementId: s.requirementId,
        requirementTitle: s.requirementTitle ?? r.title,
        courseName: r.courseName,
        dueDate: s.dueDate ?? r.dueDate,
        submissionDate: s.submissionDate,
        filePath: s.filePath,
        status: s.status, // "Submitted" | "Accepted" | "Rejected" | ...
        grade: s.grade ?? null,
        feedback: s.feedback ?? null,
      }))
    )
  );
  return lists.flat().filter((s) => s.submissionDate);
}

// { grade, status, feedback }
export const gradeSubmission = (id, data) => api(`/submission/${id}/grade`, { method: "PUT", body: data });
