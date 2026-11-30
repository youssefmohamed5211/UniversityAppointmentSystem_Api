import { api } from "./client.js";

// ---------- Student ----------

// backend → page: a requirement plus the student's own submission (or null)
export const toStudentRequirement = (r) => ({
  id: r.id,
  title: r.title,
  description: r.description ?? "",
  dueDate: r.dueDate,
  meetingTitle: r.meetingTitle ?? r.meeting?.title ?? "",
  courseName: r.courseName ?? "",
  staffName: r.staffName ?? "",
  submission: r.submission
    ? {
        id: r.submission.id,
        status: r.submission.status,
        submissionDate: r.submission.submissionDate,
        filePath: r.submission.filePath,
        grade: r.submission.grade ?? null,
        feedback: r.submission.feedback ?? null,
      }
    : null,
});

export const getMyRequirements = async () => (await api("/requirements/my")).map(toStudentRequirement);

// { requirementId, filePath }
export const submitRequirement = (data) => api("/submissions", { method: "POST", body: data });

// ---------- Staff: requirements of one meeting ----------

export const toRequirement = (r) => ({
  id: r.id,
  title: r.title,
  description: r.description ?? "",
  dueDate: r.dueDate,
  meetingId: r.meetingId,
});

export async function getMeetingRequirements(meetingId) {
  const list = (await api(`/requirements?meetingId=${meetingId}`)).map(toRequirement);
  return list.filter((r) => r.meetingId === Number(meetingId)); // no-op with the real backend
}

export async function createRequirement(values) {
  const body = { title: values.title, description: values.description ?? "", dueDate: values.dueDate, meetingId: values.meetingId };
  const saved = await api("/requirements", { method: "POST", body });
  return saved ? toRequirement(saved) : null;
}

export const deleteRequirement = (id) => api(`/requirements/${id}`, { method: "DELETE" });
