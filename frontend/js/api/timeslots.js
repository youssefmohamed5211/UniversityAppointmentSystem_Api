import { api } from "./client.js";

const PATH = "/timeslots"; // backend route: api/TimeSlots

// backend → page
export const toTimeSlot = (s) => ({
  id: s.id,
  staffId: s.staffId,
  staffName: s.staffName ?? "",
  day: s.day, // "Sunday" ... "Saturday"
  startTime: s.startTime, // "10:00:00"
  endTime: s.endTime,
  officeId: s.officeId,
  officeNumber: s.officeNumber ?? "",
  maxCapacity: s.maxCapacity ?? 1,
  isActive: s.isActive ?? true,
});

// page → backend ("10:00" from the time input → "10:00:00").
// The office isn't sent: the backend uses the staff member's own office.
const withSeconds = (t) => (t && t.length === 5 ? `${t}:00` : t);
const fromTimeSlot = (v) => ({
  day: v.day,
  startTime: withSeconds(v.startTime),
  endTime: withSeconds(v.endTime),
  maxCapacity: v.maxCapacity,
});

// ---------- Student: slots of one staff member ----------
export const getStaffTimeSlots = async (staffId) =>
  (await api(`${PATH}?staffId=${staffId}`)).map(toTimeSlot);

// ---------- Admin: every staff member's slots ----------
export const getAllTimeSlots = async () => (await api(PATH)).map(toTimeSlot);

// ---------- Staff: my own slots ----------
export const getMyTimeSlots = async () => (await api(`${PATH}/my`)).map(toTimeSlot);

// The backend answers add / edit with just "true", so read my slots again to get the saved one
export async function createTimeSlot(values) {
  await api(PATH, { method: "POST", body: fromTimeSlot(values) });
  const start = withSeconds(values.startTime);
  return (await getMyTimeSlots()).find((s) => s.day === values.day && s.startTime === start && s.isActive) ?? null;
}

// Staff and admins. refresh: false skips reading "my" slots again (an admin has none).
export async function updateTimeSlot(id, values, { refresh = true } = {}) {
  await api(`${PATH}/${id}`, { method: "PUT", body: { ...fromTimeSlot(values), isActive: values.isActive } });
  return refresh ? (await getMyTimeSlots()).find((s) => s.id === id) ?? null : null;
}

// The backend doesn't remove the slot: it turns it off (isActive = false)
export const deleteTimeSlot = (id) => api(`${PATH}/${id}`, { method: "DELETE" });
