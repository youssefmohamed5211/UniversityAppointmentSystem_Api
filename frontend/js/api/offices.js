import { api } from "./client.js";

const PATH = "/office"; // backend route: api/Office

// backend → page
export const toOffice = (o) => ({
  id: o.id,
  number: o.number,
  location: o.location ?? "",
  capacity: o.capacity ?? 0,
  description: o.description ?? "",
  isActive: o.isActive ?? true,
  departmentId: o.departmentId,
  departmentName: o.departmentName ?? "",
});

// page → backend (body of POST / PUT)
const fromOffice = (v) => ({
  number: v.number,
  location: v.location,
  capacity: v.capacity,
  description: v.description ?? "",
  isActive: v.isActive,
  departmentId: v.departmentId,
});

export const getOffices = async () => (await api(PATH)).map(toOffice);

// The backend answers add / edit with just "true", so read the list again to get the saved office
const findOffice = async (match) => (await getOffices()).find(match) ?? null;

export async function createOffice(values) {
  await api(PATH, { method: "POST", body: fromOffice(values) });
  return findOffice((o) => o.number === values.number);
}

export async function updateOffice(id, values) {
  await api(`${PATH}/${id}`, { method: "PUT", body: fromOffice(values) });
  return findOffice((o) => o.id === id);
}

export const deleteOffice = (id) => api(`${PATH}/${id}`, { method: "DELETE" });
