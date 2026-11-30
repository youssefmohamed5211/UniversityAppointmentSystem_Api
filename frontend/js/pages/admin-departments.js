import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getDepartments, createDepartment, updateDepartment, deleteDepartment, canEditDepartments } from "../api/departments.js";
import { escapeHtml } from "../utils.js";

requireRole("Administrator");
renderNavbar();

createCrudPage({
  root: document.getElementById("crud"),
  singular: "department",
  emptyIcon: "🏛️",

  load: getDepartments,
  create: createDepartment,
  update: canEditDepartments ? updateDepartment : undefined, // hides the edit button
  remove: deleteDepartment,

  searchText: (d) => `${d.name} ${d.code} ${d.description}`,

  columns: [
    {
      label: "Department",
      render: (d) => `
        <div class="cell-main">${escapeHtml(d.name)}</div>
        <div class="cell-sub">${escapeHtml(d.description || "No description")}</div>`,
    },
    { label: "Code", render: (d) => `<span class="badge mono">${escapeHtml(d.code)}</span>` },
    { label: "Courses", render: (d) => `<span class="cell-main">${d.coursesCount ?? "—"}</span>` },
    { label: "Offices", render: (d) => `<span class="cell-main">${d.officesCount ?? "—"}</span>` },
  ],

  fields: () => [
    { name: "name", label: "Department name", required: true, placeholder: "Computer Science" },
    { name: "code", label: "Code", required: true, half: true, placeholder: "CS", hint: "Short and unique, e.g. CS, SE, IS" },
    { name: "description", label: "Description", type: "textarea", placeholder: "What does this department teach?" },
  ],

  deleteText: (d) =>
    `<strong>${escapeHtml(d.name)}</strong> will be deleted. The backend will refuse if it still has courses or offices.`,
});
