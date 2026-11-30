import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getUsers, createUser, updateUser, deleteUser } from "../api/users.js";
import { getOffices } from "../api/offices.js";
import { escapeHtml, initials, avatarColor, shortDate } from "../utils.js";

requireRole("Administrator");
renderNavbar();

let offices = [];
try {
  offices = await getOffices();
} catch {
  /* the dropdown will just be empty */
}

const STAFF_ROLES = [
  { value: "Professor", label: "Professor" },
  { value: "TeachingAssistant", label: "Teaching Assistant" },
  { value: "Advisor", label: "Academic Advisor" },
  { value: "Employee", label: "Employee" },
];
const LEVELS = ["Level 1", "Level 2", "Level 3", "Level 4"];

const fullName = (u) => `${u.firstName ?? ""} ${u.lastName ?? ""}`.trim() || u.name || u.email;
const officeNumber = (u) => u.officeNumber || offices.find((o) => o.id === u.officeId)?.number || "-";
const staffRoleLabel = (r) => STAFF_ROLES.find((x) => x.value === r)?.label ?? r ?? "";

function details(u) {
  if (u.role === "Student") {
    return `${escapeHtml(u.academicLevel || "-")}${u.gpa != null ? ` · GPA ${Number(u.gpa).toFixed(2)}` : ""}`;
  }
  if (u.role === "Staff") {
    return `${escapeHtml(staffRoleLabel(u.staffRole))} · Office ${escapeHtml(officeNumber(u))}`;
  }
  return "Full access";
}

createCrudPage({
  root: document.getElementById("crud"),
  singular: "user",
  emptyIcon: "👤",
  searchPlaceholder: "Search by name or email…",

  load: getUsers,
  create: createUser,
  update: updateUser,
  remove: deleteUser,

  searchText: (u) => `${fullName(u)} ${u.email}`,

  tabs: [
    { key: "all", label: "All", filter: () => true },
    { key: "students", label: "Students", filter: (u) => u.role === "Student" },
    { key: "staff", label: "Staff", filter: (u) => u.role === "Staff" },
    { key: "admins", label: "Admins", filter: (u) => u.role === "Administrator" },
  ],

  columns: [
    {
      label: "User",
      render: (u) => `
        <div class="cell-person">
          <span class="avatar ${avatarColor(fullName(u))}">${escapeHtml(initials(fullName(u)))}</span>
          <div>
            <div class="cell-main">${escapeHtml(fullName(u))}</div>
            <div class="cell-sub">${escapeHtml(u.email)}</div>
          </div>
        </div>`,
    },
    { label: "Role", render: (u) => `<span class="badge badge--${String(u.role).toLowerCase()}">${escapeHtml(u.role === "Administrator" ? "Admin" : u.role)}</span>` },
    { label: "Details", render: (u) => `<span class="cell-sub">${details(u)}</span>` },
    { label: "Joined", render: (u) => shortDate(u.createdAt) },
    {
      label: "Status",
      render: (u) => `<span class="dot ${u.isActive ? "dot--on" : "dot--off"}">${u.isActive ? "Active" : "Disabled"}</span>`,
    },
  ],

  defaults: () => ({ isActive: true, role: "Student" }),

  fields: (user) => {
    const isStaff = (v) => v.role === "Staff";
    const isStudent = (v) => v.role === "Student";
    return [
      { name: "firstName", label: "First name", required: true, half: true },
      { name: "lastName", label: "Last name", required: true, half: true },
      { name: "email", label: "Email", type: "email", required: true, placeholder: "name@uni.edu" },
      {
        name: "password", label: user ? "New password" : "Password", type: "password",
        required: !user, half: true,
        hint: user ? "Leave empty to keep the current password" : "At least 6 characters",
        validate: (v) => (v && v.length < 6 ? "At least 6 characters" : ""),
      },
      {
        name: "role", label: "Role", type: "select", required: true, half: true,
        options: [
          { value: "Student", label: "Student" },
          { value: "Staff", label: "Staff" },
          { value: "Administrator", label: "Administrator" },
        ],
        // A user's type can't change after creation (it decides their table row)
        showIf: () => !user,
      },

      // Staff only
      { name: "staffRole", label: "Staff role", type: "select", required: true, half: true, options: STAFF_ROLES, showIf: isStaff },
      {
        name: "officeId", label: "Office", type: "select", numeric: true, required: true, half: true, showIf: isStaff,
        options: offices.filter((o) => o.isActive).map((o) => ({ value: o.id, label: `${o.number} · ${o.location}` })),
      },
      { name: "phone", label: "Phone", half: true, placeholder: "010…", showIf: isStaff },

      // Student only
      { name: "academicLevel", label: "Academic level", type: "select", required: true, half: true, showIf: isStudent, options: LEVELS.map((l) => ({ value: l, label: l })) },
      { name: "nationality", label: "Nationality", half: true, showIf: isStudent, placeholder: "Egyptian" },
      { name: "gpa", label: "GPA", type: "number", half: true, min: 0, max: 4, step: 0.01, showIf: isStudent },

      { name: "isActive", label: "Account active (can log in)", type: "checkbox" },
    ];
  },

  deleteText: (u) =>
    `<strong>${escapeHtml(fullName(u))}</strong> (${escapeHtml(u.email)}) will be deleted. Consider disabling the account instead.`,
});
