import { api } from "./client.js";

// ---------------------------------------------------------------------
//  Mappers: the ONLY place that knows the backend's property names.
//  If his JSON uses different names, change them here and nowhere else.
// ---------------------------------------------------------------------

// backend → page
export const toDepartment = (d) => ({
  id: d.id,
  name: d.deptName ?? d.name,
  code: d.code,
  description: d.description ?? "",
  coursesCount: d.coursesCount ?? d.courses?.length ?? 0,
  officesCount: d.officesCount ?? d.offices?.length ?? 0,
});

// page → backend (body of POST / PUT)
const fromDepartment = (v) => ({
  deptName: v.name,
  code: v.code,
  description: v.description ?? "",
});

// ---------------------------------------------------------------------
export const getDepartments = async () => (await api("/departments")).map(toDepartment);

export async function createDepartment(values) {
  const saved = await api("/departments", { method: "POST", body: fromDepartment(values) });
  return saved ? toDepartment(saved) : null;
}

export async function updateDepartment(id, values) {
  const saved = await api(`/departments/${id}`, { method: "PUT", body: { id, ...fromDepartment(values) } });
  return saved ? toDepartment(saved) : null;
}

export const deleteDepartment = (id) => api(`/departments/${id}`, { method: "DELETE" });
