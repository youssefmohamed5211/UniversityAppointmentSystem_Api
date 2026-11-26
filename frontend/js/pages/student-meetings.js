import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { getMyMeetings } from "../api/meetings.js";
import {
  escapeHtml, formatDate, formatTime, statusBadge,
  skeleton, emptyState, errorState, setupTabs,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

let meetings = [];
let currentTab = "upcoming";

function tabOf(m) {
  return m.status === "Scheduled" && new Date(m.endTime) >= new Date() ? "upcoming" : "past";
}

$("grid").innerHTML = skeleton(3, "skeleton--card");

try {
  meetings = await getMyMeetings();
  render();
} catch (err) {
  $("grid").innerHTML = `<div style="grid-column: 1 / -1">${errorState(err.message)}</div>`;
}

setupTabs($("tabs"), (tab) => {
  currentTab = tab;
  render();
});

$("search").addEventListener("input", render);

function render() {
  $("count-upcoming").textContent = meetings.filter((m) => tabOf(m) === "upcoming").length;
  $("count-past").textContent = meetings.filter((m) => tabOf(m) === "past").length;

  const text = $("search").value.trim().toLowerCase();
  const list = meetings
    .filter((m) => tabOf(m) === currentTab)
    .filter(
      (m) =>
        !text ||
        m.title.toLowerCase().includes(text) ||
        (m.courseName ?? "").toLowerCase().includes(text) ||
        m.staffName.toLowerCase().includes(text)
    )
    .sort((a, b) =>
      currentTab === "upcoming"
        ? new Date(a.startTime) - new Date(b.startTime)
        : new Date(b.startTime) - new Date(a.startTime)
    );

  if (!list.length) {
    const empty = text
      ? emptyState("🔍", "No matches", "Try a different search.")
      : currentTab === "upcoming"
      ? emptyState("👥", "No upcoming meetings", "When a professor adds you to a meeting, it'll show up here.")
      : emptyState("📚", "No past meetings", "Finished meetings will appear here.");
    $("grid").innerHTML = `<div style="grid-column: 1 / -1">${empty}</div>`;
    window.reveal($("grid"));
    return;
  }

  $("grid").innerHTML = list.map(card).join("");
  window.reveal($("grid"));
}

function card(m) {
  const upcoming = tabOf(m) === "upcoming";

  const location = m.onlineLink
    ? `<div class="info-row"><span>💻</span><span>Online meeting</span></div>`
    : `<div class="info-row"><span>📍</span><span>Office ${escapeHtml(m.officeNumber ?? "-")}</span></div>`;

  let action = "";
  if (upcoming && m.onlineLink) {
    action = `<a href="${escapeHtml(m.onlineLink)}" target="_blank" rel="noopener" class="btn btn--primary btn--sm">Join</a>`;
  } else if (m.requirementsCount > 0) {
    action = `<a href="/pages/student/submissions.html" class="btn btn--secondary btn--sm">Requirements</a>`;
  }

  return `
    <article class="info-card" data-reveal>
      <div class="info-card__top">
        <h3 class="info-card__title">${escapeHtml(m.title)}</h3>
        ${upcoming ? (m.onlineLink ? `<span class="badge badge--online">Online</span>` : "") : statusBadge(m.status)}
      </div>

      ${m.description ? `<p class="info-card__desc">${escapeHtml(m.description)}</p>` : ""}

      <div class="info-rows">
        <div class="info-row"><span>📅</span><span>${formatDate(m.startTime, { weekday: "long", month: "short", day: "numeric" })}</span></div>
        <div class="info-row"><span>🕒</span><span>${formatTime(m.startTime)} – ${formatTime(m.endTime)}</span></div>
        <div class="info-row"><span>👤</span><span>${escapeHtml(m.staffName)}</span></div>
        ${location}
        ${m.courseName ? `<div class="info-row"><span>📘</span><span>${escapeHtml(m.courseName)}</span></div>` : ""}
      </div>

      <div class="info-card__footer">
        <span class="hint" style="margin: 0">
          ${m.requirementsCount
            ? `📝 ${m.requirementsCount} requirement${m.requirementsCount === 1 ? "" : "s"}`
            : "No requirements"}
        </span>
        ${action}
      </div>
    </article>`;
}
