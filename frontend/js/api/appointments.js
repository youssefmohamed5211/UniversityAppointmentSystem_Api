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
export const getMyAppointments = async () => (await api("/appointment/my")).map(toAppointment);

// { timeSlotId, appointmentDate: "2026-11-30T10:00:00" }
export const bookAppointment = (data) => api("/appointment", { method: "POST", body: data });

export const cancelAppointment = (id) => api(`/appointment/${id}/cancel`, { method: "PUT" });

// ---------- Admin ----------
export const getAllAppointments = async () => (await api("/appointment")).map(toAppointment);

// ---------- Staff ----------
export const getStaffAppointments = async () => (await api("/appointment/my")).map(toAppointment);

// Declines a request that is still pending
export const rejectAppointment = (id) => api(`/appointment/${id}/reject`, { method: "PUT" });

export const approveAppointment = (id) => api(`/appointment/${id}/approve`, { method: "PUT" });

// Places already taken: [{ timeSlotId, date: "2026-12-20", count }]
export const getBookedPlaces = (staffId) => api(`/appointment/booked?staffId=${staffId}`);
