import { api } from "./client.js";

// backend → page
export const toAnnouncement = (a) => ({
  id: a.id,
  title: a.title,
  content: a.content ?? "",
  publishedAt: a.publishedAt ?? a.createdAt,
  expiredAt: a.expiredAt ?? null,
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
  publishedAt: v.publishedAt,
  expiredAt: v.expiredAt ?? null,
});

export const getAnnouncements = async () => (await api("/announcements")).map(toAnnouncement);

export async function createAnnouncement(values) {
  const saved = await api("/announcements", { method: "POST", body: fromAnnouncement(values) });
  return saved ? toAnnouncement(saved) : null;
}

export async function updateAnnouncement(id, values) {
  const saved = await api(`/announcements/${id}`, { method: "PUT", body: { id, ...fromAnnouncement(values) } });
  return saved ? toAnnouncement(saved) : null;
}

export const deleteAnnouncement = (id) => api(`/announcements/${id}`, { method: "DELETE" });
