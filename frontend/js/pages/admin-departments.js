import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { openModal } from "../components/modal.js";
import { getDepartments, createDepartment, updateDepartment, deleteDepartment, canEditDepartments } from "../api/departments.js";
import { getOffices } from "../api/offices.js";
import { getCourses } from "../api/courses.js";
import { escapeHtml } from "../utils.js";

requireRole("Administrator");
renderNavbar();

// The department API sends no offices or courses, so they are matched here by departmentId.
// null = that list couldn't be loaded (the page then shows "—")
let offices = null;
let courses = null;
const belonging = (list, d) => list?.filter((x) => x.departmentId === d.id) ?? null;

async function loadDepartments() {
  const [departments, o, c] = await Promise.all([
    getDepartments(),
    getOffices().catch(() => null),
    getCourses().catch(() => null),
  ]);
  offices = o;
  courses = c;
  return departments;
}

const countButton = (list, d, kind) => {
  const found = belonging(list, d);
  if (!found) return `<span class="cell-main">—</span>`;
  if (!found.length) return `<span class="cell-sub">None</span>`;
  return `<button class="btn btn--secondary btn--sm" data-show="${kind}" data-department="${d.id}">${found.length} ${kind}${found.length === 1 ? "" : "s"}</button>`;
};

const describe = {
  office: (o) => ({ title: o.number, detail: `${o.location} · ${o.capacity} people`, active: o.isActive }),
  course: (c) => ({ title: `${c.code} · ${c.name}`, detail: `${c.level} · ${c.creditHours} credit hours · ${c.maxCapacity} students`, active: c.isActive }),
};

const page = createCrudPage({
  root: document.getElementById("crud"),
  singular: "department",
  emptyIcon: "🏛️",

  load: loadDepartments,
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
    { label: "Courses", render: (d) => countButton(courses, d, "course") },
    { label: "Offices", render: (d) => countButton(offices, d, "office") },
  ],

  fields: () => [
    { name: "name", label: "Department name", required: true, placeholder: "Computer Science" },
    { name: "code", label: "Code", required: true, half: true, placeholder: "CS", hint: "Short and unique, e.g. CS, SE, IS" },
    { name: "description", label: "Description", type: "textarea", placeholder: "What does this department teach?" },
  ],

  deleteText: (d) =>
    `<strong>${escapeHtml(d.name)}</strong> will be deleted. The backend will refuse if it still has courses or offices.`,
});

// Click a count to see which offices / courses belong to the department
document.getElementById("crud").addEventListener("click", async (e) => {
  const button = e.target.closest("[data-show]");
  if (!button) return;

  const kind = button.dataset.show;
  const department = (await page).getItems().find((d) => d.id === Number(button.dataset.department));
  const rows = belonging(kind === "office" ? offices : courses, department).map(describe[kind]);

  openModal({
    title: `${department.name}: ${kind}s`,
    body: rows
      .map(
        (r) => `
        <div class="list-item list-item--compact">
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(r.title)}</div>
            <div class="list-item__meta"><span>${escapeHtml(r.detail)}</span></div>
          </div>
          <span class="dot ${r.active ? "dot--on" : "dot--off"}">${r.active ? "Active" : "Inactive"}</span>
        </div>`
      )
      .join(""),
    confirmText: `Manage ${kind}s`,
    cancelText: "Close",
    wide: true,
    onConfirm: () => {
      window.location.href = `/pages/admin/${kind}s.html`;
    },
  });
});
