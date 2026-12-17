import { api } from "./client.js";

// The signed-in user. Staff and students have their own "me" routes;
// the email comes from api/Authentication/Me, which works for every role.
export async function getProfile(role) {
  const route = { Staff: "/staff/me", Student: "/student/me" }[role];
  const [account, p = {}] = await Promise.all([api("/authentication/me"), route ? api(route) : undefined]);
  return {
    firstName: p.firstName ?? "",
    lastName: p.lastName ?? "",
    email: account.email,
    photo: p.photo ?? null,
    createdAt: p.createdAt ?? null,
    // Student
    academicLevel: p.academicLevel ?? "",
    nationality: p.nationality ?? "",
    gpa: p.gpa ?? null,
    dateOfBirth: p.dateOfBirth ?? null,
    // Staff
    position: p.position ?? "",
    phone: p.phone ?? "",
    bio: p.bio ?? "",
    hiredDate: p.hiredDate ?? null,
    officeNumber: p.officeNumber ?? null,
    departmentName: p.departmentName ?? null,
  };
}

// Staff only: { phone, bio }. Names are changed by an administrator.
export const updateMyStaffProfile = (values) => api("/staff/me", { method: "PUT", body: values });

export const changePassword = (currentPassword, newPassword) =>
  api("/authentication/password", { method: "PUT", body: { currentPassword, newPassword } });
