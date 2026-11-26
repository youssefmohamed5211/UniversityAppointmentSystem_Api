import { api } from "./client.js";

// Meetings the logged-in student is invited to
export const getMyMeetings = () => api("/meetings/my");
