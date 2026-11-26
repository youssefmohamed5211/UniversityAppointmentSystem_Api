import { api } from "./client.js";

// All staff members a student can book with
export const getStaffList = () => api("/staff");
