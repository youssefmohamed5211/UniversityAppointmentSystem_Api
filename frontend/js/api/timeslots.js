import { api } from "./client.js";

// backend → page
export const toTimeSlot = (s) => ({
  id: s.id,
  staffId: s.staffId,
  day: s.day, // "Sunday" ... "Saturday"
  startTime: s.startTime, // "10:00:00"
  endTime: s.endTime,
  officeId: s.officeId,
  officeNumber: s.officeNumber ?? s.office?.number ?? "",
  maxCapacity: s.maxCapacity ?? 1,
  booked: s.booked ?? 0,
  isActive: s.isActive ?? true,
});

// page → backend ("10:00" from the time input → "10:00:00")
const withSeconds = (t) => (t && t.length === 5 ? `${t}:00` : t);
const fromTimeSlot = (v) => ({
  day: v.day,
  startTime: withSeconds(v.startTime),
  endTime: withSeconds(v.endTime),
  maxCapacity: v.maxCapacity,
  officeId: v.officeId,
  isActive: v.isActive,
});

// ---------- Student: slots of one staff member ----------
export async function getStaffTimeSlots(staffId) {
  const slots = (await api(`/timeslots?staffId=${staffId}`)).map(toTimeSlot);
  // The fake data holds every staff member's slots, so filter here.
  // With the real backend this changes nothing.
  return slots.filter((s) => s.staffId === Number(staffId));
}

// ---------- Staff: my own slots ----------
export const getMyTimeSlots = async () => (await api("/timeslots/my")).map(toTimeSlot);

export async function createTimeSlot(values) {
  const saved = await api("/timeslots", { method: "POST", body: fromTimeSlot(values) });
  return saved ? toTimeSlot(saved) : null;
}

export async function updateTimeSlot(id, values) {
  const saved = await api(`/timeslots/${id}`, { method: "PUT", body: { id, ...fromTimeSlot(values) } });
  return saved ? toTimeSlot(saved) : null;
}

export const deleteTimeSlot = (id) => api(`/timeslots/${id}`, { method: "DELETE" });
