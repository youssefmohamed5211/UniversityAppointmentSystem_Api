import { api } from "./client.js";

// backend → page
export const toNotification = (n) => ({
  id: n.id,
  title: n.title,
  message: n.message ?? "",
  isRead: n.isRead ?? false,
  createdAt: n.createdAt,
});

export const getMyNotifications = async () => (await api("/notifications/my")).map(toNotification);

export const markNotificationRead = (id) => api(`/notifications/${id}/read`, { method: "PUT" });

export const markAllNotificationsRead = () => api("/notifications/read-all", { method: "PUT" });
