import { api } from "./client.js";

// backend → page (the logged-in user, whatever their role)
export const toProfile = (p) => ({
  id: p.id,
  firstName: p.firstName ?? "",
  lastName: p.lastName ?? "",
  email: p.email,
  photo: p.photo ?? null,
  createdAt: p.createdAt,
  // Student
  academicLevel: p.academicLevel ?? "",
  nationality: p.nationality ?? "",
  gpa: p.gpa ?? null,
  dateOfBirth: p.dateOfBirth ?? null,
  // Staff
  phone: p.phone ?? "",
  bio: p.bio ?? "",
  officeNumber: p.officeNumber ?? null,
  departmentName: p.departmentName ?? null,
});

export const getProfile = async () => toProfile(await api("/profile"));

// { firstName, lastName, phone?, bio? }
export async function updateProfile(values) {
  const saved = await api("/profile", { method: "PUT", body: values });
  return saved ? toProfile(saved) : null;
}

// { currentPassword, newPassword }
export const changePassword = (data) => api("/profile/password", { method: "PUT", body: data });
