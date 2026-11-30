import { api } from "./client.js";

// backend → page
export const toOffice = (o) => ({
  id: o.id,
  number: o.number,
  location: o.location ?? "",
  capacity: o.capacity ?? 0,
  description: o.description ?? "",
  isActive: o.isActive ?? true,
  departmentId: o.departmentId,
  departmentName: o.departmentName ?? o.department?.deptName ?? "",
});

// page → backend
const fromOffice = (v) => ({
  number: v.number,
  location: v.location,
  capacity: v.capacity,
  description: v.description ?? "",
  isActive: v.isActive,
  departmentId: v.departmentId,
});

export const getOffices = async () => (await api("/offices")).map(toOffice);

export async function createOffice(values) {
  const saved = await api("/offices", { method: "POST", body: fromOffice(values) });
  return saved ? toOffice(saved) : null;
}

export async function updateOffice(id, values) {
  const saved = await api(`/offices/${id}`, { method: "PUT", body: { id, ...fromOffice(values) } });
  return saved ? toOffice(saved) : null;
}

export const deleteOffice = (id) => api(`/offices/${id}`, { method: "DELETE" });
