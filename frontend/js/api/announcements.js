import { api } from "./client.js";
import { getRole } from "../auth.js";
import { fromUtc } from "../utils.js";

// backend → page
export const toAnnouncement = (a) => ({
  id: a.id,
  title: a.title,
  content: a.content ?? "",
  publishedAt: fromUtc(a.publishedAt ?? a.createdAt),
  expiredAt: fromUtc(a.expiredAt),
  departmentId: a.departmentId ?? null,
  departmentName: a.departmentName ?? a.department?.deptName ?? "",
  officeId: a.officeId ?? null,
  officeNumber: a.officeNumber ?? a.office?.number ?? null,
  publisherName:
    a.publisherName ?? (a.publisher ? `${a.publisher.firstName ?? ""} ${a.publisher.lastName ?? ""}`.trim() : ""),
});

// page → backend (the backend sets PublisherId from the logged-in user)
const fromAnnouncement = (v) => ({
  title: v.title,
  content: v.content,
  departmentId: v.departmentId,
  officeId: v.officeId ?? null,
  // the server compares these with UTC time
  publishedAt: v.publishedAt ? new Date(v.publishedAt).toISOString() : null,
  expiredAt: v.expiredAt ? new Date(v.expiredAt).toISOString() : null,
});

// The controller is called "Announcment" in the API. IncludeInactive only has an effect for admins.
const PATH = "/announcment";

export const getAnnouncements = async () => (await api(`${PATH}?IncludeInactive=true`)).map(toAnnouncement);

// What the signed-in admin / staff member can edit: everything, or only their own
export const getManagedAnnouncements = async () =>
  getRole() === "Administrator" ? getAnnouncements() : (await api(`${PATH}/my`)).map(toAnnouncement);

// The API answers create / update with true, so read the saved item back
export async function createAnnouncement(values) {
  await api(PATH, { method: "POST", body: fromAnnouncement(values) });
  const list = await getManagedAnnouncements();
  return list.reduce((newest, a) => (!newest || a.id > newest.id ? a : newest), null);
}

export async function updateAnnouncement(id, values) {
  await api(`${PATH}/${id}`, { method: "PUT", body: fromAnnouncement(values) });
  return (await getManagedAnnouncements()).find((a) => a.id === id) ?? null;
}

export const deleteAnnouncement = (id) => api(`${PATH}/${id}`, { method: "DELETE" });
