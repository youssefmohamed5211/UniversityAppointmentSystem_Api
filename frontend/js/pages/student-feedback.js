import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { showToast } from "../components/toast.js";
import { openModal } from "../components/modal.js";
import { getMyAppointments } from "../api/appointments.js";
import { getMyFeedback, sendFeedback, deleteFeedback } from "../api/feedback.js";
import {
  escapeHtml, formatDate, starsHtml, initials, avatarColor,
  skeleton, emptyState, errorState,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

let rating = 0;
let history = [];

const RATING_TEXT = ["Click a star", "Poor", "Fair", "Good", "Very good", "Excellent"];

// ---------- Staff dropdown: people the student actually met ----------
try {
  const appointments = await getMyAppointments();
  const now = new Date();

  const met = new Map();
  appointments
    .filter((a) => a.status === "Approved" && new Date(a.appointmentDate) < now)
    .forEach((a) => met.set(a.staffId, a.staffName));

  $("staff").innerHTML = met.size
    ? `<option value="">Choose a person…</option>` +
      [...met].map(([id, name]) => `<option value="${id}">${escapeHtml(name)}</option>`).join("")
    : `<option value="">No completed appointments yet</option>`;

  // Coming from "Rate" on My Appointments: feedback.html?staffId=1
  const preselect = new URLSearchParams(location.search).get("staffId");
  if (preselect && met.has(Number(preselect))) $("staff").value = preselect;
} catch (err) {
  $("staff").innerHTML = `<option value="">Couldn't load staff</option>`;
  showToast(err.message, "error");
}

// ---------- Star rating ----------
const stars = [...document.querySelectorAll("#stars .star")];

function paintStars(value) {
  stars.forEach((s) => s.classList.toggle("is-on", Number(s.dataset.value) <= value));
}

stars.forEach((star) => {
  const value = Number(star.dataset.value);
  star.addEventListener("mouseenter", () => paintStars(value));
  star.addEventListener("click", () => {
    rating = value;
    paintStars(rating);
    $("rating-text").textContent = RATING_TEXT[rating];
    $("rating-text").style.color = "";
  });
});

$("stars").addEventListener("mouseleave", () => paintStars(rating));

// ---------- Character counter ----------
$("comments").addEventListener("input", () => {
  $("char-count").textContent = $("comments").value.length;
});

$("staff").addEventListener("change", () => $("staff").classList.remove("is-invalid"));

// ---------- Submit ----------
$("feedback-form").addEventListener("submit", async (e) => {
  e.preventDefault();

  const staffId = Number($("staff").value);
  let ok = true;

  if (!staffId) {
    $("staff").classList.add("is-invalid");
    ok = false;
  }
  if (!rating) {
    $("rating-text").textContent = "Please choose a rating";
    $("rating-text").style.color = "var(--danger)";
    ok = false;
  }
  if (!ok) {
    const form = $("feedback-form").closest(".panel");
    form.classList.remove("shake");
    void form.offsetWidth;
    form.classList.add("shake");
    return;
  }

  const btn = $("send-btn");
  btn.classList.add("is-loading");
  btn.disabled = true;

  try {
    const comments = $("comments").value.trim();
    await sendFeedback({ staffId, rating, comments });

    history = (await getMyFeedback()).sort((x, y) => new Date(y.createdAt) - new Date(x.createdAt));
    renderHistory();

    // Reset the form
    $("feedback-form").reset();
    rating = 0;
    paintStars(0);
    $("rating-text").textContent = RATING_TEXT[0];
    $("char-count").textContent = "0";

    showToast("Thanks! Your feedback was sent.");
  } catch (err) {
    showToast(err.message, "error");
  } finally {
    btn.classList.remove("is-loading");
    btn.disabled = false;
  }
});

// ---------- History ----------
$("history").innerHTML = skeleton(2);

try {
  history = await getMyFeedback();
  history.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt));
  renderHistory();
} catch (err) {
  $("history").innerHTML = errorState(err.message);
}

function renderHistory() {
  if (!history.length) {
    $("history").innerHTML = emptyState("💬", "No feedback yet", "Your ratings will show up here.");
    window.reveal($("history"));
    return;
  }

  $("history").innerHTML = history
    .map(
      (f) => `
      <div class="list-item" style="align-items: flex-start" data-reveal>
        <span class="avatar ${avatarColor(f.staffName)}">${escapeHtml(initials(f.staffName))}</span>
        <div class="list-item__main">
          <div class="list-item__title">${escapeHtml(f.staffName)}</div>
          <div class="list-item__meta">
            ${starsHtml(f.rating)}
            <span>${formatDate(f.createdAt, { month: "short", day: "numeric", year: "numeric" })}</span>
          </div>
          ${f.comments ? `<p class="info-card__desc" style="margin-top: 6px">${escapeHtml(f.comments)}</p>` : ""}
        </div>
        <div class="list-item__actions"><button class="btn btn--danger-ghost btn--sm" data-delete="${f.id}">Delete</button></div>
      </div>`
    )
    .join("");

  window.reveal($("history"));
}

// Delete one of my ratings (the staff member can then be rated again)
$("history").addEventListener("click", (e) => {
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
        history = history.filter((f) => f.id !== id);
        renderHistory();
        showToast("Feedback deleted");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
