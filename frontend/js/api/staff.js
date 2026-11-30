import { api } from "./client.js";

// backend → page
export const toStaffMember = (s) => ({
  id: s.id,
  name: s.name ?? `${s.firstName ?? ""} ${s.lastName ?? ""}`.trim(),
  role: s.role ?? s.staffRole ?? "", // "Professor" | "TeachingAssistant" | "Advisor" | "Employee"
  departmentName: s.departmentName ?? s.office?.department?.deptName ?? "",
  officeNumber: s.officeNumber ?? s.office?.number ?? "",
  bio: s.bio ?? "",
});

// All staff members a student can book with
export const getStaffList = async () => (await api("/staff")).map(toStaffMember);
