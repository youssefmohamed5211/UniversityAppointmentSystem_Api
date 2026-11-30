import { api } from "./client.js";

// backend → page
// (The Courses entity uses Credit_hours / Max_Capacity / Is_Active, which become
//  credit_hours / max_Capacity / is_Active in JSON, so both spellings are accepted.)
export const toCourse = (c) => ({
  id: c.id,
  name: c.name,
  code: c.code,
  creditHours: c.creditHours ?? c.credit_hours ?? c.credit_Hours ?? 0,
  level: c.level ?? "",
  maxCapacity: c.maxCapacity ?? c.max_Capacity ?? 0,
  isActive: c.isActive ?? c.is_Active ?? true,
  departmentId: c.departmentId,
  departmentName: c.departmentName ?? c.department?.deptName ?? "",
});

// page → backend
const fromCourse = (v) => ({
  name: v.name,
  code: v.code,
  creditHours: v.creditHours,
  level: v.level,
  maxCapacity: v.maxCapacity,
  isActive: v.isActive,
  departmentId: v.departmentId,
});

export const getCourses = async () => (await api("/courses")).map(toCourse);

export async function createCourse(values) {
  const saved = await api("/courses", { method: "POST", body: fromCourse(values) });
  return saved ? toCourse(saved) : null;
}

export async function updateCourse(id, values) {
  const saved = await api(`/courses/${id}`, { method: "PUT", body: { id, ...fromCourse(values) } });
  return saved ? toCourse(saved) : null;
}

export const deleteCourse = (id) => api(`/courses/${id}`, { method: "DELETE" });
