import { api } from "./client.js";
import { fromUtc } from "../utils.js";

// backend → page
export const toFeedback = (f) => ({
  id: f.id,
  staffId: f.staffId,
  staffName: f.staffName ?? "",
  studentName: f.studentName ?? "",
  rating: f.rating,
  comments: f.comments ?? "",
  createdAt: fromUtc(f.createdAt),
});

// ---------- Student ----------
export const getMyFeedback = async () => (await api("/feedback/my")).map(toFeedback);

// { staffId, rating: 1-5, comments }
export const sendFeedback = (data) => api("/feedback", { method: "POST", body: data });

// ---------- Staff: feedback students gave me ----------
export const getStaffFeedback = async () => (await api("/feedback/my")).map(toFeedback);

// ---------- Admin ----------
export const getFeedbackForStaff = async (staffId) => (await api(`/feedback/staff/${staffId}`)).feedbacks.map(toFeedback);

export const deleteFeedback = (id) => api(`/feedback/${id}`, { method: "DELETE" });

// { averageRating, totalFeedbacks } for one staff member
export const getRating = (staffId) => api(`/feedback/staff/${staffId}`);
