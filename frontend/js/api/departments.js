import { api } from "./client.js";

const PATH = "/department"; // backend route: api/Department

// Set to true when the backend gets PUT /department/{id}; the edit button then appears
export const canEditDepartments = false;

// ---------------------------------------------------------------------
//  Mappers: the ONLY place that knows the backend's property names.
//  If his JSON uses different names, change them here and nowhere else.
// ---------------------------------------------------------------------

// backend → page
export const toDepartment = (d) => ({
  id: d.id,
  name: d.deptName,
  code: d.code,
  description: d.description ?? "",
  // null = the backend doesn't send this number (pages show "—")
  coursesCount: d.coursesCount ?? null,
  officesCount: d.officesCount ?? null,
});

// page → backend (body of POST / PUT)
const fromDepartment = (v) => ({
  deptName: v.name,
  code: v.code,
  description: v.description ?? "",
});

// ---------------------------------------------------------------------
// The backend wraps the list as { isSuccess, errors, data }
export const getDepartments = async () => (await api(PATH)).data.map(toDepartment);

export async function createDepartment(values) {
  await api(PATH, { method: "POST", body: fromDepartment(values) });
  // The backend doesn't send back the new department, so read the list again to get its id
  const all = await getDepartments();
  return all.find((d) => d.code === values.code) ?? null;
}

export async function updateDepartment(id, values) {
  const saved = await api(`${PATH}/${id}`, { method: "PUT", body: { id, ...fromDepartment(values) } });
  return saved ? toDepartment(saved) : null;
}

export const deleteDepartment = (id) => api(`${PATH}/${id}`, { method: "DELETE" });
