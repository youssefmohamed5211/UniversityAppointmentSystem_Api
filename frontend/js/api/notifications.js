import { api } from "./client.js";
import { fromUtc } from "../utils.js";

// backend → page
export const toNotification = (n) => ({
  id: n.id,
  title: n.title,
  message: n.message ?? "",
  isRead: n.isRead ?? false,
  createdAt: fromUtc(n.createdAt),
});

export const getMyNotifications = async () => (await api("/notifications")).map(toNotification);

export const markNotificationRead = (id) => api(`/notifications/${id}/read`, { method: "PUT" });

export const markAllNotificationsRead = () => api("/notifications/read-all", { method: "PUT" });

// ---------- Admin ----------
// One row per receiver
export const getAllDeliveries = async () =>
  (await api("/notifications/all")).map((n) => ({ ...n, createdAt: fromUtc(n.createdAt) }));

// { title, message, recipientIds }
export const sendNotification = (data) => api("/notifications", { method: "POST", body: data });
