import { api } from "./client.js";

// Staff and students have separate backend routes: api/Staff and api/Student.
// (There is no route that lists or creates administrators.)
export const POSITIONS = [
  { value: "Doctor", label: "Doctor" },
  { value: "TA", label: "Teaching Assistant" },
];

const routeOf = { Staff: "/staff", Student: "/student" };
const roleById = new Map(); // filled by getUsers, so edit / delete know which route to use

// backend list items → page
const fromStaff = (s) => ({
  id: s.id,
  role: "Staff",
  name: s.fullName ?? "",
  isActive: s.isActive ?? true,
  position: s.position ?? "",
  officeNumber: s.officeNumber ?? "",
  departmentName: s.departmentName ?? "",
});

const fromStudent = (s) => ({
  id: s.id,
  role: "Student",
  name: s.fullName ?? "",
  isActive: s.isActive ?? true,
  academicLevel: s.academicLevel ?? "",
  gpa: s.gpa ?? null,
});

export async function getUsers() {
  const [staff, students] = await Promise.all([api("/staff/all"), api("/student/all")]);
  const users = [...staff.map(fromStaff), ...students.map(fromStudent)];
  users.forEach((u) => roleById.set(u.id, u.role));
  return users;
}

const day = (d) => (d ? String(d).slice(0, 10) : null); // "2003-01-15T00:00:00" → "2003-01-15"

// Everything the edit form needs (the list doesn't include phone, bio, birth date …)
export async function getUserDetails(user) {
  const d = await api(`${routeOf[user.role]}/${user.id}`);
  const common = { role: user.role, firstName: d.firstName ?? "", lastName: d.lastName ?? "" };
  return user.role === "Staff"
    ? { ...common, position: d.position, phone: d.phone ?? "", bio: d.bio ?? "", officeId: d.officeId, hiredDate: day(d.hiredDate) }
    : { ...common, academicLevel: d.academicLevel ?? "", nationality: d.nationality ?? "", gpa: d.gpa, dateOfBirth: day(d.dateOfBirth) };
}

// page → backend
const staffBody = (v) => ({
  firstName: v.firstName, lastName: v.lastName, position: v.position,
  phone: v.phone, bio: v.bio, officeId: v.officeId,
});
const studentBody = (v) => ({
  firstName: v.firstName, lastName: v.lastName, nationality: v.nationality,
  gpa: v.gpa ?? 0, academicLevel: v.academicLevel, dateOfBirth: v.dateOfBirth,
});

// The backend answers add / edit with just "true", so read the list again to get the saved user
const findUser = async (match) => (await getUsers()).find(match) ?? null;

export async function createUser(v) {
  const account = { email: v.email, password: v.password };
  if (v.role === "Staff") {
    await api("/staff", { method: "POST", body: { ...account, ...staffBody(v), hiredDate: v.hiredDate } });
  } else {
    await api("/student", { method: "POST", body: { ...account, ...studentBody(v) } });
  }
  // The new user is the one with the highest id
  const users = (await getUsers()).filter((u) => u.role === v.role);
  return users.reduce((a, b) => (b.id > a.id ? b : a), users[0]) ?? null;
}

export async function updateUser(id, v) {
  const role = roleById.get(id);
  await api(`${routeOf[role]}/${id}`, { method: "PUT", body: role === "Staff" ? staffBody(v) : studentBody(v) });
  return findUser((u) => u.id === id);
}

export const deleteUser = (id) => api(`${routeOf[roleById.get(id)]}/${id}`, { method: "DELETE" });

// Students a staff member can invite to a meeting (not in the backend yet)
export const getStudents = async () =>
  (await api("/students")).map((s) => ({
    id: s.id,
    name: s.name ?? `${s.firstName ?? ""} ${s.lastName ?? ""}`.trim(),
    academicLevel: s.academicLevel ?? "",
  }));
