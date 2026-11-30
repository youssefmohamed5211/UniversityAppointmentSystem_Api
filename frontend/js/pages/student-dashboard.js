import { requireRole, getName } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { getMyAppointments } from "../api/appointments.js";
import { getMyMeetings } from "../api/meetings.js";
import { getMyRequirements } from "../api/requirements.js";
import { getAnnouncements } from "../api/announcements.js";
import {
  escapeHtml, formatDate, formatTime, dateChip, dueLabel, statusBadge,
  emptyState, errorState, skeleton, initials, avatarColor,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

// ---------- Greeting ----------
const hour = new Date().getHours();
const greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
const firstName = (getName() ?? "").split(" ")[0];
$("hello").textContent = `${greeting}${firstName ? ", " + firstName : ""} 👋`;

// ---------- Loading placeholders ----------
$("appointments-list").innerHTML = skeleton(2);
$("meetings-list").innerHTML = skeleton(2);
$("due-list").innerHTML = skeleton(3);
$("news-list").innerHTML = skeleton(2);

// Load everything at the same time. allSettled = one failing request doesn't break the rest.
const [appointmentsRes, meetingsRes, requirementsRes, newsRes] = await Promise.allSettled([
  getMyAppointments(),
  getMyMeetings(),
  getMyRequirements(),
  getAnnouncements(),
]);

const now = new Date();

// ---------- Appointments ----------
if (appointmentsRes.status === "fulfilled") {
  const upcoming = appointmentsRes.value
    .filter((a) => a.status !== "Cancelled" && new Date(a.appointmentDate) >= now)
    .sort((a, b) => new Date(a.appointmentDate) - new Date(b.appointmentDate));

  window.countUp($("stat-appointments"), upcoming.length);
  renderNextAppointment(upcoming[0]);

  $("appointments-list").innerHTML = upcoming.length
    ? upcoming.slice(0, 3).map(appointmentRow).join("")
    : emptyState("🗓️", "No upcoming appointments", "Book office hours with any staff member.",
        `<a href="/pages/student/book-appointment.html" class="btn btn--primary btn--sm">Book now</a>`);
} else {
  renderNextAppointment(null);
  $("appointments-list").innerHTML = errorState(appointmentsRes.reason.message);
}

// ---------- Meetings ----------
if (meetingsRes.status === "fulfilled") {
  const upcoming = meetingsRes.value
    .filter((m) => m.status === "Scheduled" && new Date(m.startTime) >= now)
    .sort((a, b) => new Date(a.startTime) - new Date(b.startTime));

  window.countUp($("stat-meetings"), upcoming.length);

  $("meetings-list").innerHTML = upcoming.length
    ? upcoming.slice(0, 3).map(meetingRow).join("")
    : emptyState("👥", "No upcoming meetings", "Meetings your professors invite you to will show here.");
} else {
  $("meetings-list").innerHTML = errorState(meetingsRes.reason.message);
}

// ---------- Requirements ----------
if (requirementsRes.status === "fulfilled") {
  const reqs = requirementsRes.value;
  const todo = reqs
    .filter((r) => !r.submission)
    .sort((a, b) => new Date(a.dueDate) - new Date(b.dueDate));
  const graded = reqs.filter((r) => r.submission?.grade != null);

  window.countUp($("stat-todo"), todo.length);
  window.countUp($("stat-graded"), graded.length);

  $("due-list").innerHTML = todo.length
    ? todo.slice(0, 4).map(dueRow).join("")
    : emptyState("🎉", "All caught up", "Nothing left to submit right now.");
} else {
  $("due-list").innerHTML = errorState(requirementsRes.reason.message);
}

// ---------- Announcements ----------
if (newsRes.status === "fulfilled") {
  const news = [...newsRes.value].sort((a, b) => new Date(b.publishedAt) - new Date(a.publishedAt));
  $("news-list").innerHTML = news.length
    ? news.slice(0, 3).map(newsRow).join("")
    : emptyState("📣", "No announcements", "You're up to date.");
} else {
  $("news-list").innerHTML = errorState(newsRes.reason.message);
}

window.reveal(document);

// ================= Templates =================

function renderNextAppointment(a) {
  const box = $("next-appointment");
  if (!a) {
    box.innerHTML = `
      <div>
        <div class="hero__next-label">Next appointment</div>
        <div class="hero__next-title">Nothing booked yet</div>
        <div class="hero__next-meta">Pick a time that suits you</div>
      </div>`;
    return;
  }
  box.innerHTML = `
    <span class="avatar avatar--lg ${avatarColor(a.staffName)}">${escapeHtml(initials(a.staffName))}</span>
    <div>
      <div class="hero__next-label">Next appointment</div>
      <div class="hero__next-title">${escapeHtml(a.staffName)}</div>
      <div class="hero__next-meta">
        ${formatDate(a.appointmentDate)} · ${formatTime(a.startTime)} · ${escapeHtml(a.officeNumber)}
      </div>
    </div>`;
}

function appointmentRow(a) {
  return `
    <div class="list-item" data-reveal>
      ${dateChip(a.appointmentDate)}
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(a.staffName)}</div>
        <div class="list-item__meta">
          <span>🕒 ${formatTime(a.startTime)} – ${formatTime(a.endTime)}</span>
          <span>📍 ${escapeHtml(a.officeNumber)}</span>
        </div>
      </div>
      ${statusBadge(a.status)}
    </div>`;
}

function meetingRow(m) {
  const where = m.onlineLink
    ? `<span class="badge badge--online">Online</span>`
    : `<span>📍 ${escapeHtml(m.officeNumber ?? "")}</span>`;
  return `
    <div class="list-item" data-reveal>
      ${dateChip(m.startTime)}
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(m.title)}</div>
        <div class="list-item__meta">
          <span>🕒 ${formatTime(m.startTime)}</span>
          <span>👤 ${escapeHtml(m.staffName)}</span>
          ${where}
        </div>
      </div>
    </div>`;
}

function dueRow(r) {
  const due = dueLabel(r.dueDate);
  return `
    <a href="/pages/student/submissions.html" class="list-item list-item--compact" style="color: inherit; text-decoration: none" data-reveal>
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(r.title)}</div>
        <div class="list-item__meta">
          <span>${escapeHtml(r.courseName ?? "")}</span>
          <span class="due ${due.cls}">${due.text}</span>
        </div>
      </div>
    </a>`;
}

function newsRow(n) {
  return `
    <div class="list-item list-item--compact" data-reveal>
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(n.title)}</div>
        <div class="info-card__desc" style="margin-top: 4px">${escapeHtml(n.content)}</div>
        <div class="list-item__meta" style="margin-top: 6px">
          <span>${escapeHtml(n.publisherName)}</span>
          <span>${formatDate(n.publishedAt, { month: "short", day: "numeric" })}</span>
        </div>
      </div>
    </div>`;
}
