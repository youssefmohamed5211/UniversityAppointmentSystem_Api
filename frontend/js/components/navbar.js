import { getName, getRole, logout } from "../auth.js";

// Links shown in the navbar for each role
const LINKS = {
  Student: [
    { text: "Dashboard", href: "/pages/student/dashboard.html" },
    { text: "Book Appointment", href: "/pages/student/book-appointment.html" },
    { text: "My Appointments", href: "/pages/student/my-appointments.html" },
    { text: "Meetings", href: "/pages/student/meetings.html" },
    { text: "Submissions", href: "/pages/student/submissions.html" },
  ],
  Staff: [
    { text: "Dashboard", href: "/pages/staff/dashboard.html" },
    { text: "Time Slots", href: "/pages/staff/time-slots.html" },
    { text: "Appointments", href: "/pages/staff/appointments.html" },
    { text: "Meetings", href: "/pages/staff/meetings.html" },
    { text: "Review Submissions", href: "/pages/staff/review-submissions.html" },
  ],
  Administrator: [
    { text: "Dashboard", href: "/pages/admin/dashboard.html" },
    { text: "Users", href: "/pages/admin/users.html" },
    { text: "Departments", href: "/pages/admin/departments.html" },
    { text: "Courses", href: "/pages/admin/courses.html" },
    { text: "Offices", href: "/pages/admin/offices.html" },
    { text: "Announcements", href: "/pages/admin/announcements.html" },
  ],
};

export function renderNavbar() {
  const role = getRole();
  const links = LINKS[role] ?? [];
  const current = window.location.pathname;

  const nav = document.createElement("nav");
  nav.className = "navbar";
  nav.innerHTML = `
    <a href="${links[0]?.href ?? "/index.html"}" class="navbar__brand">University Appointments</a>

    <ul class="navbar__links">
      ${links.map(l => `
        <li>
          <a href="${l.href}" class="navbar__link ${current === l.href ? "navbar__link--active" : ""}">
            ${l.text}
          </a>
        </li>
      `).join("")}
    </ul>

    <div class="navbar__user">
      <a href="/pages/shared/notifications.html" class="navbar__icon" title="Notifications">🔔</a>
      <span class="navbar__name">${getName() ?? ""}</span>
      <button id="logout-btn" class="btn btn--secondary">Logout</button>
    </div>
  `;

  document.body.prepend(nav);
  nav.querySelector("#logout-btn").addEventListener("click", logout);
}