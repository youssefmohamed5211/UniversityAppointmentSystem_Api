import { api } from "./client.js";

// backend → page
export const toMeeting = (m) => ({
  id: m.id,
  title: m.title,
  description: m.description ?? "",
  startTime: m.startTime,
  endTime: m.endTime,
  status: m.status ?? "Scheduled", // "Scheduled" | "Completed" | "Cancelled"
  onlineLink: m.onlineLink ?? null,
  staffName: m.staffName ?? "",
  officeId: m.officeId ?? null,
  officeNumber: m.officeNumber ?? m.office?.number ?? null,
  courseId: m.courseId ?? null,
  courseName: m.courseName ?? m.course?.name ?? null,
  attendeeIds: m.attendeeIds ?? m.attendees?.map((a) => a.studentId) ?? [],
  requirementsCount: m.requirementsCount ?? m.requirements?.length ?? 0,
});

// page → backend (the backend sets StaffId from the logged-in user
// and creates one MeetingAttendee row per id in attendeeIds)
const fromMeeting = (v) => ({
  title: v.title,
  description: v.description ?? "",
  startTime: v.startTime,
  endTime: v.endTime,
  onlineLink: v.onlineLink ?? null,
  officeId: v.officeId ?? null,
  courseId: v.courseId ?? null,
  attendeeIds: v.attendeeIds ?? [],
});

// ---------- Student ----------
export const getMyMeetings = async () => (await api("/meetings/my")).map(toMeeting);

// ---------- Staff ----------
export const getStaffMeetings = async () => (await api("/meetings/staff")).map(toMeeting);

export async function createMeeting(values) {
  const saved = await api("/meetings", { method: "POST", body: fromMeeting(values) });
  return saved ? toMeeting(saved) : null;
}

export async function updateMeeting(id, values) {
  const saved = await api(`/meetings/${id}`, { method: "PUT", body: { id, ...fromMeeting(values) } });
  return saved ? toMeeting(saved) : null;
}

export const cancelMeeting = (id) => api(`/meetings/${id}/cancel`, { method: "PUT" });
