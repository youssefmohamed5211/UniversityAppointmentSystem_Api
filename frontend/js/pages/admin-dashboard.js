import { requireRole, getName } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { getUsers } from "../api/users.js";
import { getDepartments } from "../api/departments.js";
import { getCourses } from "../api/courses.js";
import { getOffices } from "../api/offices.js";
import { getAnnouncements } from "../api/announcements.js";
import { escapeHtml, shortDate, initials, avatarColor, skeleton, emptyState, errorState } from "../utils.js";

requireRole("Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);

const hour = new Date().getHours();
const greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
$("hello").textContent = `${greeting}, ${(getName() ?? "Admin").split(" ")[0]} 👋`;

$("roles").innerHTML = skeleton(3);
$("dept-table").innerHTML = skeleton(3);
$("recent-users").innerHTML = skeleton(3);
$("news").innerHTML = skeleton(2);

const [usersRes, deptRes, coursesRes, officesRes, newsRes] = await Promise.allSettled([
  getUsers(),
  getDepartments(),
  getCourses(),
  getOffices(),
  getAnnouncements(),
]);

const ok = (r) => (r.status === "fulfilled" ? r.value : null);
const users = ok(usersRes);
const departments = ok(deptRes);
const courses = ok(coursesRes);
const offices = ok(officesRes);

// ---------- Numbers ----------
window.countUp($("stat-students"), users ? users.filter((u) => u.role === "Student").length : 0);
window.countUp($("stat-staff"), users ? users.filter((u) => u.role === "Staff").length : 0);
window.countUp($("stat-departments"), departments?.length ?? 0);
window.countUp($("stat-courses"), courses ? courses.filter((c) => c.isActive).length : 0);

// ---------- Users by role ----------
if (users) {
  const roles = [
    { label: "Students", count: users.filter((u) => u.role === "Student").length, cls: "" },
    { label: "Staff", count: users.filter((u) => u.role === "Staff").length, cls: "bar__fill--pink" },
    { label: "Administrators", count: users.filter((u) => u.role === "Administrator").length, cls: "bar__fill--amber" },
  ];
  const max = Math.max(1, ...roles.map((r) => r.count));
  $("roles").innerHTML = `
    <div class="bars">
      ${roles
        .map(
          (r) => `
        <div>
          <div class="bar__head"><span>${r.label}</span><span>${r.count}</span></div>
          <div class="bar__track"><div class="bar__fill ${r.cls}" data-width="${(r.count / max) * 100}"></div></div>
        </div>`
        )
        .join("")}
    </div>
    <p class="hint" style="margin-top: 14px">${users.filter((u) => !u.isActive).length} disabled account(s)</p>`;
  // animate the bars
  requestAnimationFrame(() =>
    requestAnimationFrame(() => $("roles").querySelectorAll(".bar__fill").forEach((b) => (b.style.width = b.dataset.width + "%")))
  );

  const recent = [...users].sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt)).slice(0, 5);
  $("recent-users").innerHTML = recent
    .map((u) => {
      const name = `${u.firstName} ${u.lastName}`.trim() || u.email;
      return `
        <div class="list-item list-item--compact" data-reveal>
          <span class="avatar ${avatarColor(name)}">${escapeHtml(initials(name))}</span>
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(name)}</div>
            <div class="list-item__meta"><span>${escapeHtml(u.role)}</span><span>Joined ${shortDate(u.createdAt)}</span></div>
          </div>
        </div>`;
    })
    .join("");
} else {
  $("roles").innerHTML = errorState(usersRes.reason.message);
  $("recent-users").innerHTML = errorState(usersRes.reason.message);
}

// ---------- Departments overview ----------
if (departments) {
  $("dept-table").innerHTML = departments.length
    ? `<div class="table-card">
         <table class="table">
           <thead><tr><th>Department</th><th>Active courses</th><th>Offices</th></tr></thead>
           <tbody>
             ${departments
               .map((d) => {
                 const c = courses ? courses.filter((x) => x.departmentId === d.id && x.isActive).length : d.coursesCount ?? "—";
                 const o = offices ? offices.filter((x) => x.departmentId === d.id).length : d.officesCount ?? "—";
                 return `<tr><td><div class="cell-main">${escapeHtml(d.name)}</div><div class="cell-sub mono">${escapeHtml(d.code)}</div></td><td>${c}</td><td>${o}</td></tr>`;
               })
               .join("")}
           </tbody>
         </table>
       </div>`
    : emptyState("🏛️", "No departments yet", "Create the first one on the Departments page.",
        `<a href="/pages/admin/departments.html" class="btn btn--primary btn--sm">Add department</a>`);
} else {
  $("dept-table").innerHTML = errorState(deptRes.reason.message);
}

// ---------- Latest announcements ----------
if (newsRes.status === "fulfilled") {
  const news = [...newsRes.value].sort((a, b) => new Date(b.publishedAt) - new Date(a.publishedAt)).slice(0, 3);
  $("news").innerHTML = news.length
    ? news
        .map(
          (n) => `
        <div class="list-item list-item--compact" data-reveal>
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(n.title)}</div>
            <div class="list-item__meta"><span>${escapeHtml(n.departmentName)}</span><span>${shortDate(n.publishedAt)}</span></div>
          </div>
        </div>`
        )
        .join("")
    : emptyState("📣", "No announcements", "Post one from the Announcements page.");
} else {
  $("news").innerHTML = errorState(newsRes.reason.message);
}

window.reveal(document);
