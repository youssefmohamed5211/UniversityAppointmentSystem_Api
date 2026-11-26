import { api } from "./client.js";

// Feedback the student already sent
export const getMyFeedback = () => api("/feedback/my");

// { staffId, rating: 1-5, comments }
export const sendFeedback = (data) => api("/feedback", { method: "POST", body: data });
