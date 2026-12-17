import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { createCrudPage } from "../components/crud.js";
import { getManagedAnnouncements, createAnnouncement, updateAnnouncement, deleteAnnouncement } from "../api/announcements.js";
import { getDepartments } from "../api/departments.js";
import { getOffices } from "../api/offices.js";
import { escapeHtml, shortDate, formatTime, toInputDateTime, toLocalIso } from "../utils.js";

requireRole("Administrator", "Staff");
renderNavbar();

const [deptRes, officeRes] = await Promise.allSettled([getDepartments(), getOffices()]);
const departments = deptRes.status === "fulfilled" ? deptRes.value : [];
const offices = officeRes.status === "fulfilled" ? officeRes.value : [];

const deptName = (a) => a.departmentName || departments.find((d) => d.id === a.departmentId)?.name || "-";
const officeNumber = (a) => a.officeNumber || offices.find((o) => o.id === a.officeId)?.number || null;

// Active = published and not expired yet
function stateOf(a) {
  const now = new Date();
  if (a.publishedAt && new Date(a.publishedAt) > now) return "Scheduled";
  if (a.expiredAt && new Date(a.expiredAt) < now) return "Expired";
  return "Active";
}

createCrudPage({
  root: document.getElementById("crud"),
  singular: "announcement",
  emptyIcon: "📣",

  load: async () => (await getManagedAnnouncements()).sort((a, b) => new Date(b.publishedAt) - new Date(a.publishedAt)),
  create: createAnnouncement,
  update: updateAnnouncement,
  remove: deleteAnnouncement,

  searchText: (a) => `${a.title} ${a.content} ${deptName(a)}`,

  tabs: [
    { key: "all", label: "All", filter: () => true },
    { key: "active", label: "Active", filter: (a) => stateOf(a) === "Active" },
    { key: "scheduled", label: "Scheduled", filter: (a) => stateOf(a) === "Scheduled" },
    { key: "expired", label: "Expired", filter: (a) => stateOf(a) === "Expired" },
  ],

  columns: [
    {
      label: "Announcement",
      render: (a) => `
        <div class="cell-main">${escapeHtml(a.title)}</div>
        <div class="cell-sub" style="max-width: 420px">${escapeHtml(a.content)}</div>`,
    },
    {
      label: "Audience",
      render: (a) => `${escapeHtml(deptName(a))}${officeNumber(a) ? `<div class="cell-sub">Office ${escapeHtml(officeNumber(a))}</div>` : ""}`,
    },
    {
      label: "Published",
      render: (a) => `${shortDate(a.publishedAt)}<div class="cell-sub">${a.expiredAt ? `until ${shortDate(a.expiredAt)}` : "No end date"}</div>`,
    },
    {
      label: "Status",
      render: (a) => {
        const s = stateOf(a);
        const cls = { Active: "badge--active", Scheduled: "badge--pending", Expired: "badge--expired" }[s];
        return `<span class="badge ${cls}">${s}</span>`;
      },
    },
  ],

  // Dates go into datetime-local inputs as "2026-11-30T10:00"
  toFormValues: (a) => ({ ...a, publishedAt: toInputDateTime(a.publishedAt), expiredAt: toInputDateTime(a.expiredAt) }),
  defaults: () => ({ publishedAt: toInputDateTime(toLocalIso(new Date())) }),

  fields: () => [
    { name: "title", label: "Title", required: true, placeholder: "Office hours moved this week" },
    { name: "content", label: "Message", type: "textarea", required: true },
    {
      name: "departmentId", label: "Department", type: "select", numeric: true, required: true, half: true,
      options: departments.map((d) => ({ value: d.id, label: d.name })),
    },
    {
      name: "officeId", label: "Office (optional)", type: "select", numeric: true, half: true, placeholder: "No specific office",
      options: offices.map((o) => ({ value: o.id, label: o.number })),
    },
    { name: "publishedAt", label: "Publish at", type: "datetime-local", required: true, half: true },
    {
      name: "expiredAt", label: "Expires at (optional)", type: "datetime-local", half: true,
      validate: (v, all) => (v && all.publishedAt && v <= all.publishedAt ? "Must be after the publish date" : ""),
    },
  ],

  deleteText: (a) => `“${escapeHtml(a.title)}” will be removed for everyone.`,
});
