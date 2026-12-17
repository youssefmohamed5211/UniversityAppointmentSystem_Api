import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getAllMeetings, cancelMeeting } from "../api/meetings.js";
import { escapeHtml, formatDate, formatTime, dateChip, statusBadge, skeleton, emptyState, errorState } from "../utils.js";

requireRole("Administrator");
renderNavbar();

const list = document.getElementById("list");
let meetings = [];

list.innerHTML = skeleton(3);
try {
  meetings = (await getAllMeetings()).sort((a, b) => new Date(b.startTime) - new Date(a.startTime));
  render();
} catch (err) {
  list.innerHTML = errorState(err.message);
}

function render() {
  list.innerHTML = meetings.length
    ? meetings
        .map(
          (m) => `
      <div class="list-item" data-reveal>
        ${dateChip(m.startTime)}
        <div class="list-item__main">
          <div class="list-item__title">${escapeHtml(m.title)}</div>
          <div class="list-item__meta">
            <span>👤 ${escapeHtml(m.staffName)}</span>
            <span>🕒 ${formatDate(m.startTime)} ${formatTime(m.startTime)} – ${formatTime(m.endTime)}</span>
            <span>📍 ${escapeHtml(m.onlineLink ? "Online" : m.officeNumber ?? "-")}</span>
            <span>🎓 ${m.attendeeIds.length} invited</span>
          </div>
        </div>
        ${statusBadge(m.status)}
        <div class="list-item__actions"><button class="btn btn--danger-ghost btn--sm" data-cancel="${m.id}">Cancel</button></div>
      </div>`
        )
        .join("")
    : emptyState("👥", "No meetings yet", "Meetings created by staff appear here.");
  window.reveal(list);
}

list.addEventListener("click", (e) => {
  const btn = e.target.closest("[data-cancel]");
  if (!btn) return;
  const meeting = meetings.find((m) => m.id === Number(btn.dataset.cancel));

  openModal({
    title: "Cancel this meeting?",
    body: `<p><strong>${escapeHtml(meeting.title)}</strong> will be removed and the invited students notified.</p>`,
    confirmText: "Cancel meeting",
    cancelText: "Keep it",
    danger: true,
    onConfirm: async () => {
      try {
        await cancelMeeting(meeting.id);
        meetings = meetings.filter((m) => m !== meeting);
        render();
        showToast("Meeting cancelled");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
