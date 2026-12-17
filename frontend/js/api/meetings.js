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
// and creates one MeetingAttendee row per invited student)
const fromMeeting = (v) => ({
  title: v.title,
  description: v.description ?? "",
  startTime: v.startTime,
  endTime: v.endTime,
  onlineLink: v.onlineLink ?? null,
  officeId: v.officeId ?? null,
  courseId: v.courseId ?? null,
  studentIds: v.attendeeIds ?? [],
});

// The controller is called "Meeting" in the API. "my" = organised by me (staff) or inviting me (student).
const PATH = "/meeting";

export const getMyMeetings = async () => (await api(`${PATH}/my`)).map(toMeeting);
export const getStaffMeetings = getMyMeetings;

// The API answers create / update with true, so read the saved meeting back
export async function createMeeting(values) {
  await api(PATH, { method: "POST", body: fromMeeting(values) });
  const list = await getMyMeetings();
  return list.reduce((newest, m) => (!newest || m.id > newest.id ? m : newest), null);
}

export async function updateMeeting(id, values) {
  await api(`${PATH}/${id}`, { method: "PUT", body: fromMeeting(values) });
  return (await getMyMeetings()).find((m) => m.id === id) ?? null;
}

// Cancelling removes the meeting (the API refuses while it still has requirements)
export const cancelMeeting = (id) => api(`${PATH}/${id}`, { method: "DELETE" });

// ---------- Admin ----------
export const getAllMeetings = async () => (await api(PATH)).map(toMeeting);
