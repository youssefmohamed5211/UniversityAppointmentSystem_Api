import { api } from "./client.js";

// Requirements from the student's meetings, each with the student's submission (or null)
export const getMyRequirements = () => api("/requirements/my");

// { requirementId, filePath }
export const submitRequirement = (data) => api("/submissions", { method: "POST", body: data });
