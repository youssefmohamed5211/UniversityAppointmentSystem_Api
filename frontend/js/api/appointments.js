import { api } from "./client.js";

// backend → page (same shape for the student view and the staff view)
export const toAppointment = (a) => ({
  id: a.id,
  appointmentDate: a.appointmentDate,
  startTime: a.startTime ?? a.timeSlot?.startTime,
  endTime: a.endTime ?? a.timeSlot?.endTime,
  status: a.status, // "Pending" | "Approved" | "Cancelled"
  // who you're meeting (student view)
  staffId: a.staffId,
  staffName: a.staffName ?? "",
  // who booked (staff view)
  studentId: a.studentId,
  studentName: a.studentName ?? "",
  academicLevel: a.academicLevel ?? "",
  // where
  officeNumber: a.officeNumber ?? a.timeSlot?.office?.number ?? "",
  officeLocation: a.officeLocation ?? a.timeSlot?.office?.location ?? "",
});

// ---------- Student ----------
export const getMyAppointments = async () => (await api("/appointments/my")).map(toAppointment);

// { staffId, timeSlotId, appointmentDate: "2026-11-30T10:00:00" }
export const bookAppointment = (data) => api("/appointments", { method: "POST", body: data });

export const cancelAppointment = (id) => api(`/appointments/${id}/cancel`, { method: "PUT" });

// ---------- Staff ----------
export const getStaffAppointments = async () => (await api("/appointments/staff")).map(toAppointment);

export const approveAppointment = (id) => api(`/appointments/${id}/approve`, { method: "PUT" });
