import { getName, getRole, logout } from "../auth.js";
import { escapeHtml, initials, avatarColor } from "../utils.js";
import { getMyNotifications } from "../api/notifications.js";
import { toggleTheme } from "../theme.js";

// Links shown in the navbar for each role
const LINKS = {
  Student: [
    { text: "Dashboard", href: "/pages/student/dashboard.html" },
    { text: "Book Appointment", href: "/pages/student/book-appointment.html" },
    { text: "My Appointments", href: "/pages/student/my-appointments.html" },
    { text: "Meetings", href: "/pages/student/meetings.html" },
    { text: "Submissions", href: "/pages/student/submissions.html" },
    { text: "Feedback", href: "/pages/student/feedback.html" },
    { text: "Announcements", href: "/pages/shared/announcements.html" },
  ],
  Staff: [
    { text: "Dashboard", href: "/pages/staff/dashboard.html" },
    { text: "Time Slots", href: "/pages/staff/time-slots.html" },
    { text: "Appointments", href: "/pages/staff/appointments.html" },
    { text: "Meetings", href: "/pages/staff/meetings.html" },
    { text: "Submissions", href: "/pages/staff/review-submissions.html" },
    { text: "Feedback", href: "/pages/staff/feedback.html" },
    { text: "Announcements", href: "/pages/staff/announcements.html" },
  ],
  Administrator: [
    { text: "Dashboard", href: "/pages/admin/dashboard.html" },
    { text: "Users", href: "/pages/admin/users.html" },
    { text: "Departments", href: "/pages/admin/departments.html" },
    { text: "Courses", href: "/pages/admin/courses.html" },
    { text: "Offices", href: "/pages/admin/offices.html" },
    { text: "Time Slots", href: "/pages/admin/time-slots.html" },
    { text: "Appointments", href: "/pages/admin/appointments.html" },
    { text: "Feedback", href: "/pages/admin/feedback.html" },
    { text: "Meetings", href: "/pages/admin/meetings.html" },
    { text: "Send Notices", href: "/pages/admin/notifications.html" },
    { text: "Announcements", href: "/pages/admin/announcements.html" },
  ],
};

const ROLE_LABELS = { Student: "Student", Staff: "Staff", Administrator: "Admin" };

export function renderNavbar() {
  const role = getRole();
  const name = getName() ?? "";
  const links = LINKS[role] ?? [];
  const current = window.location.pathname;

  const nav = document.createElement("nav");
  nav.className = "navbar";
  nav.innerHTML = `
    <button class="navbar__icon navbar__toggle" id="nav-toggle" aria-label="Open menu" aria-expanded="false">
      <svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round">
        <path d="M4 7h16M4 12h16M4 17h16" />
      </svg>
    </button>

    <a href="${links[0]?.href ?? "/index.html"}" class="navbar__brand">
      <span class="navbar__mark">
        <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="#fff" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M22 10 12 5 2 10l10 5 10-5Z" />
          <path d="M6 12v5c3 2 9 2 12 0v-5" />
        </svg>
      </span>
      UniAppoint
    </a>

    <ul class="navbar__links">
      ${links
        .map(
          (l) => `
        <li>
          <a href="${l.href}" class="navbar__link ${current === l.href ? "navbar__link--active" : ""}">${l.text}</a>
        </li>`
        )
        .join("")}
    </ul>

    <div class="navbar__user">
      <button id="theme-btn" class="navbar__icon theme-toggle" title="Switch light / dark mode" aria-label="Switch light / dark mode">
        <svg class="theme-toggle__sun" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <circle cx="12" cy="12" r="4" />
          <path d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41" />
        </svg>
        <svg class="theme-toggle__moon" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M21 12.8A9 9 0 1 1 11.2 3a7 7 0 0 0 9.8 9.8Z" />
        </svg>
      </button>

      <a href="/pages/shared/notifications.html" class="navbar__icon" title="Notifications" aria-label="Notifications">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M6 8a6 6 0 0 1 12 0c0 7 3 9 3 9H3s3-2 3-9" />
          <path d="M10.3 21a1.94 1.94 0 0 0 3.4 0" />
        </svg>
        <span class="navbar__icon-dot" id="nav-dot" hidden></span>
      </a>

      <a href="/pages/shared/profile.html" class="navbar__avatar-link" title="My profile">
        <span class="avatar ${avatarColor(name)}">${escapeHtml(initials(name) || "?")}</span>
        <div class="navbar__who">
          <div class="navbar__name">${escapeHtml(name)}</div>
          <div class="navbar__role">${escapeHtml(ROLE_LABELS[role] ?? role ?? "")}</div>
        </div>
      </a>

      <button id="logout-btn" class="navbar__icon" title="Log out" aria-label="Log out">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
          <path d="m16 17 5-5-5-5M21 12H9" />
        </svg>
      </button>
    </div>
  `;

  document.body.prepend(nav);

  nav.querySelector("#logout-btn").addEventListener("click", logout);
  nav.querySelector("#theme-btn").addEventListener("click", toggleTheme);

  // Mobile menu
  const toggle = nav.querySelector("#nav-toggle");
  toggle.addEventListener("click", () => {
    const open = nav.classList.toggle("is-open");
    toggle.setAttribute("aria-expanded", String(open));
  });

  refreshUnreadDot();
}

// Pink dot on the bell when there are unread notifications
export async function refreshUnreadDot() {
  const dot = document.getElementById("nav-dot");
  if (!dot) return;
  try {
    const list = await getMyNotifications();
    dot.hidden = !list.some((n) => !n.isRead);
  } catch {
    dot.hidden = true; // endpoint not ready yet: just hide the dot
  }
}
