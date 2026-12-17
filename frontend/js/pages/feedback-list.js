// Staff: the ratings students gave me. Admin: everyone's ratings, with delete.
import { requireRole, getRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getStaffFeedback, getFeedbackForStaff, deleteFeedback } from "../api/feedback.js";
import { getStaffList } from "../api/staff.js";
import {
  escapeHtml, formatDate, starsHtml, initials, avatarColor,
  skeleton, emptyState, errorState,
} from "../utils.js";

requireRole("Staff", "Administrator");
renderNavbar();

const list = document.getElementById("list");
const isAdmin = getRole() === "Administrator";
let items = [];

list.innerHTML = skeleton(3);

async function load() {
  if (!isAdmin) return getStaffFeedback();
  const staff = await getStaffList({ activeOnly: false });
  return (await Promise.all(staff.map((s) => getFeedbackForStaff(s.id)))).flat();
}

try {
  items = (await load()).sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
  render();
} catch (err) {
  list.innerHTML = errorState(err.message);
}

function render() {
  if (!items.length) {
    list.innerHTML = emptyState("💬", "No feedback yet", "Ratings appear here after students send them.");
    window.reveal(list);
    return;
  }

  const average = items.reduce((sum, f) => sum + f.rating, 0) / items.length;

  list.innerHTML =
    `<p class="hint" data-reveal>Average ${average.toFixed(1)} out of 5 from ${items.length} review${items.length === 1 ? "" : "s"}.</p>` +
    items
      .map(
        (f) => `
      <div class="list-item" style="align-items: flex-start" data-reveal>
        <span class="avatar ${avatarColor(f.studentName)}">${escapeHtml(initials(f.studentName))}</span>
        <div class="list-item__main">
          <div class="list-item__title">${escapeHtml(f.studentName)}${isAdmin ? ` → ${escapeHtml(f.staffName)}` : ""}</div>
          <div class="list-item__meta">
            ${starsHtml(f.rating)}
            <span>${formatDate(f.createdAt, { month: "short", day: "numeric", year: "numeric" })}</span>
          </div>
          ${f.comments ? `<p class="info-card__desc" style="margin-top: 6px">${escapeHtml(f.comments)}</p>` : ""}
        </div>
        ${isAdmin ? `<div class="list-item__actions"><button class="btn btn--danger-ghost btn--sm" data-delete="${f.id}">Delete</button></div>` : ""}
      </div>`
      )
      .join("");

  window.reveal(list);
}

list.addEventListener("click", (e) => {
  const btn = e.target.closest("[data-delete]");
  if (!btn) return;
  const id = Number(btn.dataset.delete);

  openModal({
    title: "Delete this feedback?",
    body: "<p>It will be permanently removed.</p>",
    confirmText: "Delete",
    danger: true,
    onConfirm: async () => {
      try {
        await deleteFeedback(id);
        items = items.filter((f) => f.id !== id);
        render();
        showToast("Feedback deleted");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
