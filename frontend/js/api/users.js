import { api } from "./client.js";

// backend → page
export const toUser = (u) => {
  const first = u.firstName ?? "";
  const last = u.lastName ?? "";
  return {
    id: u.id,
    firstName: first,
    lastName: last,
    name: u.name ?? `${first} ${last}`.trim(),
    email: u.email,
    role: u.userType ?? u.role ?? u.discriminator, // "Student" | "Staff" | "Administrator"
    isActive: u.isActive ?? true,
    createdAt: u.createdAt,
    // Staff
    staffRole: u.staffRole ?? null,
    phone: u.phone ?? "",
    officeId: u.officeId ?? null,
    officeNumber: u.officeNumber ?? u.office?.number ?? null,
    // Student
    academicLevel: u.academicLevel ?? "",
    nationality: u.nationality ?? "",
    gpa: u.gpa ?? null,
  };
};

// page → backend
const fromUser = (v) => {
  const body = {
    firstName: v.firstName,
    lastName: v.lastName,
    email: v.email,
    userType: v.role,
    isActive: v.isActive,
  };
  if (v.password) body.password = v.password; // only sent when filled in
  if (v.role === "Staff") Object.assign(body, { staffRole: v.staffRole, phone: v.phone, officeId: v.officeId });
  if (v.role === "Student") Object.assign(body, { academicLevel: v.academicLevel, nationality: v.nationality, gpa: v.gpa });
  return body;
};

export const getUsers = async () => (await api("/users")).map(toUser);

export async function createUser(values) {
  const saved = await api("/users", { method: "POST", body: fromUser(values) });
  return saved ? toUser(saved) : null;
}

export async function updateUser(id, values) {
  const saved = await api(`/users/${id}`, { method: "PUT", body: { id, ...fromUser(values) } });
  return saved ? toUser(saved) : null;
}

export const deleteUser = (id) => api(`/users/${id}`, { method: "DELETE" });

// Students a staff member can invite to a meeting
export const getStudents = async () =>
  (await api("/students")).map((s) => ({
    id: s.id,
    name: s.name ?? `${s.firstName ?? ""} ${s.lastName ?? ""}`.trim(),
    academicLevel: s.academicLevel ?? "",
  }));
