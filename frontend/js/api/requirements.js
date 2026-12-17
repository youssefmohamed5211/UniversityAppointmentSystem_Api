import { api } from "./client.js";
import { getMyMeetings } from "./meetings.js";

// The controller is called "Reuirement" in the API
const PATH = "/reuirement";

export const toRequirement = (r) => ({
  id: r.id,
  title: r.title,
  description: r.description ?? "",
  dueDate: r.dueDate,
  meetingId: r.meetingId,
  meetingTitle: r.meetingTitle ?? "",
});

// My requirements with the course and staff name taken from their meeting
export async function getRequirementsWithMeeting() {
  const [list, meetings] = await Promise.all([api(`${PATH}/my`), getMyMeetings()]);
  return list.map((r) => {
    const meeting = meetings.find((m) => m.id === r.meetingId);
    return { ...toRequirement(r), courseName: meeting?.courseName ?? "", staffName: meeting?.staffName ?? "" };
  });
}

// ---------- Student ----------

// Each requirement plus the student's own submission (or null)
export async function getMyRequirements() {
  const [requirements, submissions] = await Promise.all([getRequirementsWithMeeting(), api("/submission/my")]);
  return requirements.map((r) => {
    const s = submissions.find((x) => x.requirementId === r.id && x.submissionDate);
    return {
      ...r,
      submission: s
        ? {
            id: s.id,
            status: s.status,
            submissionDate: s.submissionDate,
            filePath: s.filePath,
            grade: s.grade ?? null,
            feedback: s.feedback ?? null,
          }
        : null,
    };
  });
}

// { requirementId, filePath }
export const submitRequirement = (data) => api("/submission", { method: "POST", body: data });

// ---------- Staff: requirements of one meeting ----------

export const getMeetingRequirements = async (meetingId) =>
  (await api(`${PATH}/meeting/${meetingId}`)).map(toRequirement);

export async function createRequirement(values) {
  const body = { title: values.title, description: values.description, dueDate: values.dueDate, meetingId: values.meetingId };
  await api(PATH, { method: "POST", body });
  const list = await getMeetingRequirements(values.meetingId);
  return list.reduce((newest, r) => (!newest || r.id > newest.id ? r : newest), null);
}

export const deleteRequirement = (id) => api(`${PATH}/${id}`, { method: "DELETE" });
