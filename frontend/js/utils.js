// Small helpers used by many pages.

// Always use this before putting text from the API into innerHTML
export function escapeHtml(value = "") {
  return String(value ?? "").replace(/[&<>"']/g, (c) =>
    ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c])
  );
}

// "2026-11-30T10:00:00" -> "Mon, Nov 30"
export function formatDate(value, options = { weekday: "short", month: "short", day: "numeric" }) {
  return new Date(value).toLocaleDateString("en-US", options);
}

// "10:00:00" or "2026-11-30T10:00:00" -> "10:00 AM"
export function formatTime(value) {
  if (!value) return "";
  if (/^\d{1,2}:\d{2}/.test(value)) {
    const [h, m] = value.split(":").map(Number);
    const d = new Date();
    d.setHours(h, m, 0, 0);
    return d.toLocaleTimeString("en-US", { hour: "numeric", minute: "2-digit" });
  }
  return new Date(value).toLocaleTimeString("en-US", { hour: "numeric", minute: "2-digit" });
}

// Calendar-style block: 30 / NOV
export function dateChip(value, muted = false) {
  const d = new Date(value);
  return `
    <div class="date-chip ${muted ? "date-chip--muted" : ""}">
      <div class="date-chip__day">${d.getDate()}</div>
      <div class="date-chip__month">${d.toLocaleDateString("en-US", { month: "short" })}</div>
    </div>`;
}

// "Dr. Sara Ali" -> "SA"
export function initials(name = "?") {
  return name
    .split(/\s+/)
    .filter((w) => w && !/^(dr|prof|eng)\.?$/i.test(w))
    .slice(0, 2)
    .map((w) => w[0].toUpperCase())
    .join("");
}

// Picks one of the avatar colors based on the name, so a person always gets the same color
export function avatarColor(name = "") {
  const colors = ["", "avatar--amber", "avatar--green", "avatar--blue"];
  const sum = [...name].reduce((s, c) => s + c.charCodeAt(0), 0);
  return colors[sum % colors.length];
}

export function daysUntil(value) {
  const start = new Date();
  start.setHours(0, 0, 0, 0);
  const end = new Date(value);
  end.setHours(0, 0, 0, 0);
  return Math.round((end - start) / 86400000);
}

// Text + CSS class for a due date
export function dueLabel(value) {
  const d = daysUntil(value);
  if (d < 0) return { text: `${-d} day${d === -1 ? "" : "s"} overdue`, cls: "due--soon" };
  if (d === 0) return { text: "Due today", cls: "due--soon" };
  if (d <= 3) return { text: `Due in ${d} day${d === 1 ? "" : "s"}`, cls: "due--soon" };
  return { text: `Due ${formatDate(value)}`, cls: "due--ok" };
}

export function statusBadge(status) {
  return `<span class="badge badge--${escapeHtml(String(status).toLowerCase())}">${escapeHtml(status)}</span>`;
}

const DAYS = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

// Next date for a weekly time slot: ("Monday", "10:00:00") -> Date of the coming Monday 10:00
export function nextDateForSlot(dayName, startTime) {
  const now = new Date();
  const date = new Date(now);
  const [h, m] = startTime.split(":").map(Number);
  date.setHours(h, m, 0, 0);

  let diff = (DAYS.indexOf(dayName) - now.getDay() + 7) % 7;
  if (diff === 0 && date <= now) diff = 7;
  date.setDate(date.getDate() + diff);
  return date;
}

// Date -> "2026-11-30T10:00:00" (local time, the format the backend expects)
export function toLocalIso(date) {
  const p = (n) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${p(date.getMonth() + 1)}-${p(date.getDate())}T${p(date.getHours())}:${p(date.getMinutes())}:00`;
}

// The API stores some times in UTC but sends them without the "Z": turn them into local time
export function fromUtc(value) {
  if (!value) return null;
  return toLocalIso(new Date(/Z|[+-]\d\d:\d\d$/.test(value) ? value : `${value}Z`));
}

export function skeleton(count = 3, cls = "") {
  return Array.from({ length: count }, () => `<div class="skeleton ${cls}"></div>`).join("");
}

export function emptyState(icon, title, text, action = "") {
  return `
    <div class="empty" data-reveal>
      <div class="empty__icon">${icon}</div>
      <h3>${escapeHtml(title)}</h3>
      <p>${escapeHtml(text)}</p>
      ${action}
    </div>`;
}

export function errorState(message) {
  return emptyState("⚠️", "Couldn't load this", message);
}

// Read-only stars: ★★★★☆
export function starsHtml(rating) {
  return `<span class="stars stars--small" aria-label="${rating} out of 5">${[1, 2, 3, 4, 5]
    .map((n) => `<span class="star ${n <= rating ? "is-on" : ""}">★</span>`)
    .join("")}</span>`;
}

// Wire up a set of .tab buttons. onChange gets the clicked tab's data-tab value.
export function setupTabs(container, onChange) {
  container.addEventListener("click", (e) => {
    const tab = e.target.closest(".tab");
    if (!tab) return;
    container.querySelectorAll(".tab").forEach((t) => t.classList.toggle("is-active", t === tab));
    onChange(tab.dataset.tab);
  });
}

// "2026-11-30T10:00:00" -> "2026-11-30T10:00" (for <input type="datetime-local">)
export function toInputDateTime(value) {
  return value ? String(value).slice(0, 16) : "";
}

// "10:00:00" -> "10:00" (for <input type="time">)
export function toInputTime(value) {
  return value ? String(value).slice(0, 5) : "";
}

// Date-only text for tables: "Nov 30, 2026"
export function shortDate(value) {
  return value ? formatDate(value, { month: "short", day: "numeric", year: "numeric" }) : "-";
}
