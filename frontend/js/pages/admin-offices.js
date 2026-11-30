import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getOffices, createOffice, updateOffice, deleteOffice } from "../api/offices.js";
import { getDepartments } from "../api/departments.js";
import { escapeHtml } from "../utils.js";

requireRole("Administrator");
renderNavbar();

let departments = [];
try {
  departments = await getDepartments();
} catch {
  /* the dropdown will just be empty */
}

const deptName = (o) => o.departmentName || departments.find((d) => d.id === o.departmentId)?.name || "-";

createCrudPage({
  root: document.getElementById("crud"),
  singular: "office",
  emptyIcon: "🚪",

  load: getOffices,
  create: createOffice,
  update: updateOffice,
  remove: deleteOffice,

  searchText: (o) => `${o.number} ${o.location} ${deptName(o)}`,

  tabs: [
    { key: "all", label: "All", filter: () => true },
    { key: "active", label: "Active", filter: (o) => o.isActive },
    { key: "inactive", label: "Inactive", filter: (o) => !o.isActive },
  ],

  columns: [
    {
      label: "Office",
      render: (o) => `
        <div class="cell-main mono">${escapeHtml(o.number)}</div>
        <div class="cell-sub">${escapeHtml(o.location)}</div>`,
    },
    { label: "Department", render: (o) => escapeHtml(deptName(o)) },
    { label: "Capacity", render: (o) => `${o.capacity} people` },
    { label: "Notes", render: (o) => `<span class="cell-sub">${escapeHtml(o.description || "-")}</span>` },
    {
      label: "Status",
      render: (o) => `<span class="dot ${o.isActive ? "dot--on" : "dot--off"}">${o.isActive ? "Active" : "Inactive"}</span>`,
    },
  ],

  defaults: () => ({ isActive: true }),

  fields: () => [
    { name: "number", label: "Office number", required: true, half: true, placeholder: "B-204" },
    { name: "capacity", label: "Capacity", type: "number", required: true, half: true, min: 1, placeholder: "4" },
    { name: "location", label: "Location", required: true, placeholder: "Building B, 2nd floor" },
    {
      name: "departmentId", label: "Department", type: "select", numeric: true, required: true,
      options: departments.map((d) => ({ value: d.id, label: d.name })),
    },
    { name: "description", label: "Notes", type: "textarea", placeholder: "Optional" },
    { name: "isActive", label: "Active (can be used for office hours)", type: "checkbox" },
  ],

  deleteText: (o) =>
    `Office <strong>${escapeHtml(o.number)}</strong> will be deleted. Staff and time slots using it must be moved first.`,
});
