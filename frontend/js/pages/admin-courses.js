import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getCourses, createCourse, updateCourse, deleteCourse, toggleCourse, canEditCourses } from "../api/courses.js";
import { getDepartments } from "../api/departments.js";
import { escapeHtml } from "../utils.js";

requireRole("Administrator");
renderNavbar();

// Departments: for the dropdown and to show names in the table
let departments = [];
try {
  departments = await getDepartments();
} catch {
  /* the dropdown will just be empty */
}

const deptName = (c) => c.departmentName || departments.find((d) => d.id === c.departmentId)?.name || "-";
const LEVELS = ["Level 1", "Level 2", "Level 3", "Level 4"];

createCrudPage({
  root: document.getElementById("crud"),
  singular: "course",
  emptyIcon: "📘",

  load: getCourses,
  create: createCourse,
  update: canEditCourses ? updateCourse : undefined, // hides the edit button
  remove: deleteCourse,
  action: {
    label: (c) => (c.isActive ? "Deactivate" : "Activate"),
    run: async (c) => {
      c.isActive = await toggleCourse(c.id);
      return `${c.code} is now ${c.isActive ? "active" : "inactive"}`;
    },
  },

  searchText: (c) => `${c.name} ${c.code} ${deptName(c)} ${c.level}`,

  tabs: [
    { key: "all", label: "All", filter: () => true },
    { key: "active", label: "Active", filter: (c) => c.isActive },
    { key: "inactive", label: "Inactive", filter: (c) => !c.isActive },
  ],

  columns: [
    {
      label: "Course",
      render: (c) => `
        <div class="cell-main">${escapeHtml(c.name)}</div>
        <div class="cell-sub mono">${escapeHtml(c.code)}</div>`,
    },
    { label: "Department", render: (c) => escapeHtml(deptName(c)) },
    { label: "Level", render: (c) => escapeHtml(c.level || "-") },
    { label: "Credit hours", render: (c) => c.creditHours },
    { label: "Capacity", render: (c) => c.maxCapacity },
    {
      label: "Status",
      render: (c) => `<span class="dot ${c.isActive ? "dot--on" : "dot--off"}">${c.isActive ? "Active" : "Inactive"}</span>`,
    },
  ],

  defaults: () => ({ isActive: true, creditHours: 3 }),

  fields: () => [
    { name: "name", label: "Course name", required: true, placeholder: "Database Systems" },
    { name: "code", label: "Code", required: true, half: true, placeholder: "CS301" },
    {
      name: "departmentId", label: "Department", type: "select", numeric: true, required: true, half: true,
      options: departments.map((d) => ({ value: d.id, label: d.name })),
    },
    { name: "level", label: "Level", type: "select", required: true, half: true, options: LEVELS.map((l) => ({ value: l, label: l })) },
    { name: "creditHours", label: "Credit hours", type: "number", required: true, half: true, min: 1, max: 6 },
    { name: "maxCapacity", label: "Max students", type: "number", required: true, half: true, min: 1 },
  ],

  deleteText: (c) => `<strong>${escapeHtml(c.name)}</strong> (${escapeHtml(c.code)}) will be deleted.`,
});
