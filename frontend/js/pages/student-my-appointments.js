import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getMyAppointments, cancelAppointment } from "../api/appointments.js";
import {
  escapeHtml, formatDate, formatTime, dateChip, statusBadge,
  skeleton, emptyState, errorState, setupTabs,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

let appointments = [];
let currentTab = "upcoming";

// Which tab each appointment belongs to
function tabOf(a) {
  if (a.status === "Cancelled") return "cancelled";
  return new Date(a.appointmentDate) >= new Date() ? "upcoming" : "past";
}

$("list").innerHTML = skeleton(4);

try {
  appointments = await getMyAppointments();
  render();
} catch (err) {
  $("list").innerHTML = errorState(err.message);
}

setupTabs($("tabs"), (tab) => {
  currentTab = tab;
  render();
});

$("search").addEventListener("input", render);

function render() {
  // Tab counters
  for (const tab of ["upcoming", "past", "cancelled"]) {
    $(`count-${tab}`).textContent = appointments.filter((a) => tabOf(a) === tab).length;
  }

  const text = $("search").value.trim().toLowerCase();
  const list = appointments
    .filter((a) => tabOf(a) === currentTab)
    .filter((a) => !text || a.staffName.toLowerCase().includes(text))
    .sort((a, b) =>
      currentTab === "upcoming"
        ? new Date(a.appointmentDate) - new Date(b.appointmentDate)  // soonest first
        : new Date(b.appointmentDate) - new Date(a.appointmentDate)  // newest first
    );

  if (!list.length) {
    const messages = {
      upcoming: ["🗓️", "No upcoming appointments", "When you book office hours, they'll show up here.",
        `<a href="/pages/student/book-appointment.html" class="btn btn--primary btn--sm">Book an appointment</a>`],
      past: ["📚", "No past appointments", "Appointments you've attended will appear here."],
      cancelled: ["🙌", "Nothing cancelled", "You haven't cancelled any appointments."],
    };
    $("list").innerHTML = text
      ? emptyState("🔍", "No matches", `No appointments with "${text}".`)
      : emptyState(...messages[currentTab]);
    window.reveal($("list"));
    return;
  }

  $("list").innerHTML = list.map(row).join("");
  window.reveal($("list"));
}

function row(a) {
  const tab = tabOf(a);

  let actions = "";
  if (tab === "upcoming") {
    actions = `<button class="btn btn--danger-ghost btn--sm" data-cancel="${a.id}">Cancel</button>`;
  } else if (tab === "past") {
    actions = `
      <a href="/pages/student/feedback.html?staffId=${a.staffId}" class="btn btn--secondary btn--sm">Rate</a>
      <a href="/pages/student/book-appointment.html?staffId=${a.staffId}" class="btn btn--ghost btn--sm">Book again</a>`;
  }

  return `
    <div class="list-item" data-reveal>
      ${dateChip(a.appointmentDate, tab !== "upcoming")}
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(a.staffName)}</div>
        <div class="list-item__meta">
          <span>📅 ${formatDate(a.appointmentDate, { weekday: "long" })}</span>
          <span>🕒 ${formatTime(a.startTime)} – ${formatTime(a.endTime)}</span>
          <span>📍 ${escapeHtml(a.officeNumber)}${a.officeLocation ? " · " + escapeHtml(a.officeLocation) : ""}</span>
        </div>
      </div>
      ${statusBadge(a.status)}
      <div class="list-item__actions">${actions}</div>
    </div>`;
}

// Cancel button (one listener for the whole list)
$("list").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-cancel]");
  if (!btn) return;

  const appointment = appointments.find((a) => a.id === Number(btn.dataset.cancel));

  openModal({
    title: "Cancel this appointment?",
    body: `
      <p>Your appointment with <strong>${escapeHtml(appointment.staffName)}</strong> on
      ${formatDate(appointment.appointmentDate, { weekday: "long", month: "long", day: "numeric" })}
      at ${formatTime(appointment.startTime)} will be cancelled.</p>
      <p class="hint">The slot becomes free for other students.</p>`,
    confirmText: "Yes, cancel it",
    cancelText: "Keep it",
    danger: true,
    onConfirm: async () => {
      try {
        await cancelAppointment(appointment.id);
        appointment.status = "Cancelled";
        render();
        showToast("Appointment cancelled");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
