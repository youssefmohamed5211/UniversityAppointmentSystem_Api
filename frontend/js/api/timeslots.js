import { api } from "./client.js";

// Weekly office-hour slots of one staff member
export async function getStaffTimeSlots(staffId) {
  const slots = await api(`/timeslots?staffId=${staffId}`);
  // The mock file holds every staff member's slots, so filter here.
  // With the real backend this filter changes nothing.
  return slots.filter((s) => s.staffId === Number(staffId));
}
