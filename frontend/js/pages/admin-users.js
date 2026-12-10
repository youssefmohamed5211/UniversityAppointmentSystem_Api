import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getUsers, getUserDetails, createUser, updateUser, deleteUser, POSITIONS } from "../api/users.js";
import { getOffices } from "../api/offices.js";
import { escapeHtml, initials, avatarColor } from "../utils.js";

requireRole("Administrator");
renderNavbar();

let offices = [];
try {
  offices = await getOffices();
} catch {
  /* the dropdown will just be empty */
}

const LEVELS = ["Level 1", "Level 2", "Level 3", "Level 4"];
const positionLabel = (p) => POSITIONS.find((x) => x.value === p)?.label ?? p ?? "";

function details(u) {
  if (u.role === "Student") {
    return `${escapeHtml(u.academicLevel || "-")}${u.gpa != null ? ` · GPA ${Number(u.gpa).toFixed(2)}` : ""}`;
  }
  return `${escapeHtml(positionLabel(u.position))} · Office ${escapeHtml(u.officeNumber || "-")} · ${escapeHtml(u.departmentName || "-")}`;
}

createCrudPage({
  root: document.getElementById("crud"),
  singular: "user",
  emptyIcon: "👤",
  searchPlaceholder: "Search by name…",

  load: getUsers,
  create: createUser,
  update: updateUser,
  remove: deleteUser,
  toFormValues: getUserDetails, // loads phone, bio, birth date … for the edit form

  searchText: (u) => `${u.name} ${u.role} ${u.departmentName ?? ""} ${u.academicLevel ?? ""}`,

  tabs: [
    { key: "all", label: "All", filter: () => true },
    { key: "students", label: "Students", filter: (u) => u.role === "Student" },
    { key: "staff", label: "Staff", filter: (u) => u.role === "Staff" },
  ],

  columns: [
    {
      label: "User",
      render: (u) => `
        <div class="cell-person">
          <span class="avatar ${avatarColor(u.name)}">${escapeHtml(initials(u.name))}</span>
          <div class="cell-main">${escapeHtml(u.name)}</div>
        </div>`,
    },
    { label: "Role", render: (u) => `<span class="badge badge--${u.role.toLowerCase()}">${escapeHtml(u.role)}</span>` },
    { label: "Details", render: (u) => `<span class="cell-sub">${details(u)}</span>` },
    {
      label: "Status",
      render: (u) => `<span class="dot ${u.isActive ? "dot--on" : "dot--off"}">${u.isActive ? "Active" : "Disabled"}</span>`,
    },
  ],

  defaults: () => ({ role: "Student", position: "Doctor", hiredDate: new Date().toISOString().slice(0, 10) }),

  fields: (user) => {
    const isStaff = (v) => v.role === "Staff";
    const isStudent = (v) => v.role === "Student";
    const adding = !user;
    return [
      { name: "firstName", label: "First name", required: true, half: true },
      { name: "lastName", label: "Last name", required: true, half: true },

      // Only when adding: the backend can't change email, password or role later
      { name: "email", label: "Email", type: "email", required: true, half: true, placeholder: "name@university.edu", showIf: () => adding },
      {
        name: "password", label: "Password", type: "password", required: true, half: true, showIf: () => adding,
        hint: "At least 6 characters, with a capital letter, a small letter and a number",
        // The same rules as the backend's password settings
        validate: (v) =>
          !v ? "" : v.length < 6 ? "At least 6 characters"
          : !/[A-Z]/.test(v) || !/[a-z]/.test(v) || !/\d/.test(v) ? "Needs a capital letter, a small letter and a number" : "",
      },
      {
        name: "role", label: "Role", type: "select", required: true, showIf: () => adding,
        options: [{ value: "Student", label: "Student" }, { value: "Staff", label: "Staff" }],
      },

      // Staff only
      { name: "position", label: "Position", type: "select", required: true, half: true, options: POSITIONS, showIf: isStaff },
      {
        name: "officeId", label: "Office", type: "select", numeric: true, required: true, half: true, showIf: isStaff,
        options: offices.filter((o) => o.isActive).map((o) => ({ value: o.id, label: `${o.number} · ${o.departmentName}` })),
      },
      { name: "phone", label: "Phone", required: true, half: true, placeholder: "010…", showIf: isStaff },
      { name: "hiredDate", label: "Hired on", type: "date", half: true, showIf: (v) => adding && isStaff(v) },
      { name: "bio", label: "Bio", type: "textarea", required: true, placeholder: "What can students come to you for?", showIf: isStaff },

      // Student only
      { name: "academicLevel", label: "Academic level", type: "select", required: true, half: true, showIf: isStudent, options: LEVELS.map((l) => ({ value: l, label: l })) },
      { name: "nationality", label: "Nationality", required: true, half: true, showIf: isStudent, placeholder: "Egyptian" },
      { name: "gpa", label: "GPA", type: "number", half: true, min: 0, max: 4, step: 0.01, showIf: isStudent },
      { name: "dateOfBirth", label: "Date of birth", type: "date", required: true, half: true, showIf: isStudent },
    ];
  },

  deleteText: (u) =>
    `<strong>${escapeHtml(u.name)}</strong> and their login will be deleted. The backend refuses if they already have appointments, meetings or other records.`,
});
