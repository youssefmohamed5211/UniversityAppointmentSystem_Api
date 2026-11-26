import { api } from "./client.js";

// Student's own appointments
export const getMyAppointments = () => api("/appointments/my");

// { staffId, timeSlotId, appointmentDate: "2026-11-30T10:00:00" }
export const bookAppointment = (data) => api("/appointments", { method: "POST", body: data });

export const cancelAppointment = (id) => api(`/appointments/${id}/cancel`, { method: "PUT" });
