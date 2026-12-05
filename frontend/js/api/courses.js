import { api } from "./client.js";

const PATH = "/course"; // backend route: api/Course

// Set to true when the backend gets PUT /course/{id}; the edit button then appears
export const canEditCourses = false;

// backend → page
export const toCourse = (c) => ({
  id: c.id,
  name: c.name,
  code: c.code,
  creditHours: c.creditHours ?? 0,
  level: c.level ?? "",
  maxCapacity: c.maxCapacity ?? 0,
  isActive: c.isActive ?? true,
  departmentId: c.departmentId,
  departmentName: c.departmentName ?? "",
});

// page → backend (body of POST / PUT). A new course always starts active.
const fromCourse = (v) => ({
  name: v.name,
  code: v.code,
  creditHours: v.creditHours,
  level: v.level,
  maxCapacity: v.maxCapacity,
  departmentId: v.departmentId,
});

export const getCourses = async () => (await api(PATH)).map(toCourse);

export async function createCourse(values) {
  await api(PATH, { method: "POST", body: fromCourse(values) });
  // The backend answers just "true", so read the list again to get the saved course
  return (await getCourses()).find((c) => c.code === values.code) ?? null;
}

export async function updateCourse(id, values) {
  await api(`${PATH}/${id}`, { method: "PUT", body: { id, ...fromCourse(values) } });
  return (await getCourses()).find((c) => c.id === id) ?? null;
}

export const deleteCourse = (id) => api(`${PATH}/${id}`, { method: "DELETE" });

// Switches active / inactive and returns the new state
export const toggleCourse = (id) => api(`${PATH}/${id}/status`, { method: "PATCH" });
