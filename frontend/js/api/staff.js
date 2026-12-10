import { api } from "./client.js";

// backend → page
export const toStaffMember = (s) => ({
  id: s.id,
  name: s.fullName ?? "",
  role: s.position ?? "", // "Doctor" | "TA"
  departmentName: s.departmentName ?? "",
  officeNumber: s.officeNumber ?? "",
  bio: s.bio ?? "",
  isActive: s.isActive ?? true,
});

// Staff members (backend route: api/Staff/all). Students only see active ones.
export const getStaffList = async ({ activeOnly = true } = {}) =>
  (await api(`/staff/all${activeOnly ? "?isActive=true" : ""}`)).map(toStaffMember);
