import { requireRole, getRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getStaffAppointments, getAllAppointments, approveAppointment, rejectAppointment, cancelAppointment } from "../api/appointments.js";
import {
  escapeHtml, formatDate, formatTime, dateChip, statusBadge, initials, avatarColor,
  skeleton, emptyState, errorState, setupTabs,
} from "../utils.js";

requireRole("Staff", "Administrator");
const isAdmin = getRole() === "Administrator";
renderNavbar();

const $ = (id) => document.getElementById(id);

let appointments = [];
let currentTab = "pending";

function tabOf(a) {
  if (a.status === "Cancelled") return "cancelled";
  if (new Date(a.appointmentDate) < new Date()) return "past";
  return a.status === "Pending" ? "pending" : "upcoming";
}

$("list").innerHTML = skeleton(4);

try {
  appointments = await (isAdmin ? getAllAppointments() : getStaffAppointments());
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
  for (const t of ["pending", "upcoming", "past", "cancelled"]) {
    $(`count-${t}`).textContent = appointments.filter((a) => tabOf(a) === t).length;
  }

  const text = $("search").value.trim().toLowerCase();
  const list = appointments
    .filter((a) => tabOf(a) === currentTab)
    .filter((a) => !text || a.studentName.toLowerCase().includes(text) || (isAdmin && a.staffName.toLowerCase().includes(text)))
    .sort((a, b) =>
      currentTab === "past" || currentTab === "cancelled"
        ? new Date(b.appointmentDate) - new Date(a.appointmentDate)
        : new Date(a.appointmentDate) - new Date(b.appointmentDate)
    );

  if (!list.length) {
    const empty = {
      pending: ["🎉", "No pending requests", "When students book your time slots, their requests appear here."],
      upcoming: ["🗓️", "No upcoming appointments", "Approved requests show up here."],
      past: ["📚", "No past appointments", "Finished appointments appear here."],
      cancelled: ["🙌", "Nothing cancelled", "Declined or cancelled appointments appear here."],
    }[currentTab];
    $("list").innerHTML = text ? emptyState("🔍", "No matches", "Try another name.") : emptyState(...empty);
    window.reveal($("list"));
    return;
  }

  $("list").innerHTML = list.map(row).join("");
  window.reveal($("list"));
}

function row(a) {
  const tab = tabOf(a);
  let actions = "";
  if (tab === "pending") {
    actions = `
      <button class="btn btn--primary btn--sm" data-approve="${a.id}"><span class="btn__spinner"></span><span class="btn__text">Approve</span></button>
      <button class="btn btn--danger-ghost btn--sm" data-decline="${a.id}">Decline</button>`;
  } else if (tab === "upcoming") {
    actions = `<button class="btn btn--danger-ghost btn--sm" data-decline="${a.id}">Cancel</button>`;
  }

  return `
    <div class="list-item" data-reveal>
      ${dateChip(a.appointmentDate, tab === "past" || tab === "cancelled")}
      <span class="avatar ${avatarColor(a.studentName)}">${escapeHtml(initials(a.studentName))}</span>
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(a.studentName)}</div>
        <div class="list-item__meta">
          <span>📅 ${formatDate(a.appointmentDate, { weekday: "long" })}</span>
          <span>🕒 ${formatTime(a.startTime)} – ${formatTime(a.endTime)}</span>
          ${isAdmin ? `<span>👤 with ${escapeHtml(a.staffName)}</span>` : ""}
          ${a.officeNumber ? `<span>📍 ${escapeHtml(a.officeNumber)}</span>` : ""}
          ${a.academicLevel ? `<span>🎓 ${escapeHtml(a.academicLevel)}</span>` : ""}
        </div>
      </div>
      ${statusBadge(a.status)}
      <div class="list-item__actions">${actions}</div>
    </div>`;
}

$("list").addEventListener("click", async (e) => {
  const approve = e.target.closest("[data-approve]");
  const decline = e.target.closest("[data-decline]");

  if (approve) {
    const a = appointments.find((x) => x.id === Number(approve.dataset.approve));
    approve.classList.add("is-loading");
    approve.disabled = true;
    try {
      await approveAppointment(a.id);
      a.status = "Approved";
      render();
      showToast(`Approved. ${a.studentName} will be notified.`);
    } catch (err) {
      showToast(err.message, "error");
      approve.classList.remove("is-loading");
      approve.disabled = false;
    }
  }

  if (decline) {
    const a = appointments.find((x) => x.id === Number(decline.dataset.decline));
    const isRequest = a.status === "Pending";
    openModal({
      title: isRequest ? "Decline this request?" : "Cancel this appointment?",
      body: `<p><strong>${escapeHtml(a.studentName)}</strong> · ${formatDate(a.appointmentDate, { weekday: "long", month: "long", day: "numeric" })} at ${formatTime(a.startTime)}.</p>
             <p class="hint">The student will be notified and the place becomes free again.</p>`,
      confirmText: isRequest ? "Decline" : "Cancel appointment",
      cancelText: "Keep it",
      danger: true,
      onConfirm: async () => {
        try {
          await (isRequest ? rejectAppointment : cancelAppointment)(a.id);
          a.status = "Cancelled";
          render();
          showToast(isRequest ? "Request declined" : "Appointment cancelled");
        } catch (err) {
          showToast(err.message, "error");
          return false;
        }
      },
    });
  }
});
