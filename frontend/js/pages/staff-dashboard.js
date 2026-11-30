import { requireRole, getName } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { showToast } from "../components/toast.js";
import { openModal } from "../components/modal.js";
import { getStaffAppointments, approveAppointment, cancelAppointment } from "../api/appointments.js";
import { getStaffMeetings } from "../api/meetings.js";
import { getStaffSubmissions } from "../api/submissions.js";
import { getStaffFeedback } from "../api/feedback.js";
import {
  escapeHtml, formatDate, formatTime, dateChip, starsHtml, initials, avatarColor,
  skeleton, emptyState, errorState,
} from "../utils.js";

requireRole("Staff");
renderNavbar();

const $ = (id) => document.getElementById(id);
const now = new Date();
const isToday = (d) => new Date(d).toDateString() === now.toDateString();

const hour = now.getHours();
const greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";
$("hello").textContent = `${greeting}, ${getName() ?? ""} 👋`;

["pending-list", "today-list", "grading-list", "feedback-list"].forEach((id) => ($(id).innerHTML = skeleton(2)));

const [appRes, meetRes, subRes, fbRes] = await Promise.allSettled([
  getStaffAppointments(),
  getStaffMeetings(),
  getStaffSubmissions(),
  getStaffFeedback(),
]);

let appointments = appRes.status === "fulfilled" ? appRes.value : null;
const meetings = meetRes.status === "fulfilled" ? meetRes.value : null;

// ---------- Pending requests (with quick approve / decline) ----------
function renderAppointments() {
  if (!appointments) {
    $("pending-list").innerHTML = errorState(appRes.reason.message);
    return;
  }
  const pending = appointments
    .filter((a) => a.status === "Pending" && new Date(a.appointmentDate) >= now)
    .sort((a, b) => new Date(a.appointmentDate) - new Date(b.appointmentDate));

  $("stat-pending").textContent = pending.length;

  $("pending-list").innerHTML = pending.length
    ? pending
        .slice(0, 4)
        .map(
          (a) => `
        <div class="list-item" data-reveal>
          ${dateChip(a.appointmentDate)}
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(a.studentName)}</div>
            <div class="list-item__meta">
              <span>🕒 ${formatTime(a.startTime)} – ${formatTime(a.endTime)}</span>
              <span>${escapeHtml(a.academicLevel)}</span>
            </div>
          </div>
          <div class="list-item__actions">
            <button class="btn btn--primary btn--sm" data-approve="${a.id}"><span class="btn__spinner"></span><span class="btn__text">Approve</span></button>
            <button class="btn btn--danger-ghost btn--sm" data-decline="${a.id}">Decline</button>
          </div>
        </div>`
        )
        .join("")
    : emptyState("🎉", "No pending requests", "New booking requests will show up here.");

  renderToday();
  window.reveal($("pending-list"));
}

$("pending-list").addEventListener("click", async (e) => {
  const approve = e.target.closest("[data-approve]");
  const decline = e.target.closest("[data-decline]");

  if (approve) {
    const a = appointments.find((x) => x.id === Number(approve.dataset.approve));
    approve.classList.add("is-loading");
    approve.disabled = true;
    try {
      await approveAppointment(a.id);
      a.status = "Approved";
      showToast(`Approved ${a.studentName}'s appointment`);
      renderAppointments();
    } catch (err) {
      showToast(err.message, "error");
      approve.classList.remove("is-loading");
      approve.disabled = false;
    }
  }

  if (decline) {
    const a = appointments.find((x) => x.id === Number(decline.dataset.decline));
    openModal({
      title: "Decline this request?",
      body: `<p><strong>${escapeHtml(a.studentName)}</strong> asked for ${formatDate(a.appointmentDate)} at ${formatTime(a.startTime)}. They'll be notified that it was declined.</p>`,
      confirmText: "Decline",
      danger: true,
      onConfirm: async () => {
        try {
          await cancelAppointment(a.id);
          a.status = "Cancelled";
          showToast("Request declined");
          renderAppointments();
        } catch (err) {
          showToast(err.message, "error");
          return false;
        }
      },
    });
  }
});

// ---------- Today's schedule: approved appointments + meetings ----------
function renderToday() {
  const items = [];
  (appointments ?? [])
    .filter((a) => a.status === "Approved" && isToday(a.appointmentDate))
    .forEach((a) => items.push({ time: a.appointmentDate, start: a.startTime, end: a.endTime, title: a.studentName, kind: "Appointment", where: a.officeNumber }));
  (meetings ?? [])
    .filter((m) => m.status === "Scheduled" && isToday(m.startTime))
    .forEach((m) => items.push({ time: m.startTime, start: m.startTime, end: m.endTime, title: m.title, kind: "Meeting", where: m.onlineLink ? "Online" : m.officeNumber }));

  items.sort((a, b) => new Date(a.time) - new Date(b.time));
  window.countUp($("stat-today"), items.filter((i) => i.kind === "Appointment").length);

  $("today-list").innerHTML = items.length
    ? items
        .map(
          (i) => `
        <div class="list-item list-item--compact" data-reveal>
          <div class="date-chip" style="width: 72px"><div class="date-chip__day" style="font-size: 1rem">${formatTime(i.start)}</div></div>
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(i.title)}</div>
            <div class="list-item__meta"><span>${i.kind}</span><span>until ${formatTime(i.end)}</span>${i.where ? `<span>📍 ${escapeHtml(i.where)}</span>` : ""}</div>
          </div>
        </div>`
        )
        .join("")
    : emptyState("☕", "Nothing scheduled today", "Approved appointments and meetings for today appear here.");
}

renderAppointments();

// ---------- Upcoming meetings ----------
if (meetings) {
  window.countUp($("stat-meetings"), meetings.filter((m) => m.status === "Scheduled" && new Date(m.endTime) >= now).length);
}

// ---------- Submissions waiting for a grade ----------
if (subRes.status === "fulfilled") {
  const waiting = subRes.value
    .filter((s) => s.grade == null)
    .sort((a, b) => new Date(a.submissionDate) - new Date(b.submissionDate));
  window.countUp($("stat-grading"), waiting.length);

  $("grading-list").innerHTML = waiting.length
    ? waiting
        .slice(0, 4)
        .map(
          (s) => `
        <a href="/pages/staff/review-submissions.html" class="list-item list-item--compact" style="color: inherit; text-decoration: none" data-reveal>
          <span class="avatar ${avatarColor(s.studentName)}">${escapeHtml(initials(s.studentName))}</span>
          <div class="list-item__main">
            <div class="list-item__title">${escapeHtml(s.studentName)}</div>
            <div class="list-item__meta"><span>${escapeHtml(s.requirementTitle)}</span></div>
          </div>
        </a>`
        )
        .join("")
    : emptyState("✅", "All graded", "Nothing is waiting for you.");
} else {
  $("grading-list").innerHTML = errorState(subRes.reason.message);
}

// ---------- Feedback ----------
if (fbRes.status === "fulfilled") {
  const fb = [...fbRes.value].sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
  const avg = fb.length ? fb.reduce((s, f) => s + f.rating, 0) / fb.length : 0;

  $("rating-box").innerHTML = `
    <div>
      <div class="hero__next-label">Student rating</div>
      <div class="hero__next-title" style="font-size: 1.6rem">${fb.length ? avg.toFixed(1) : "-"} <span style="font-size: 1rem; color: var(--accent)">★</span></div>
      <div class="hero__next-meta">${fb.length} review${fb.length === 1 ? "" : "s"}</div>
    </div>`;

  $("feedback-list").innerHTML = fb.length
    ? fb
        .slice(0, 3)
        .map(
          (f) => `
        <div class="list-item list-item--compact" style="align-items: flex-start" data-reveal>
          <div class="list-item__main">
            <div class="list-item__meta" style="margin: 0 0 4px">${starsHtml(f.rating)}<span>${escapeHtml(f.studentName)}</span></div>
            <div class="info-card__desc">${escapeHtml(f.comments || "No comment")}</div>
          </div>
        </div>`
        )
        .join("")
    : emptyState("💬", "No feedback yet", "Students can rate you after an appointment.");
} else {
  $("rating-box").innerHTML = `<div><div class="hero__next-label">Student rating</div><div class="hero__next-title">-</div></div>`;
  $("feedback-list").innerHTML = errorState(fbRes.reason.message);
}

window.reveal(document);
