import { api } from "./client.js";

export const getAnnouncements = () => api("/announcements");
