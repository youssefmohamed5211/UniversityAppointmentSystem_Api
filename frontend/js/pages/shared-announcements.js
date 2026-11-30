import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { getAnnouncements } from "../api/announcements.js";
import { escapeHtml, dateChip, formatDate, skeleton, emptyState, errorState } from "../utils.js";

requireRole("Student", "Staff", "Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);
let news = [];

$("list").innerHTML = skeleton(3);

try {
  const now = new Date();
  news = (await getAnnouncements())
    // only what's live: published and not expired
    .filter((a) => (!a.publishedAt || new Date(a.publishedAt) <= now) && (!a.expiredAt || new Date(a.expiredAt) >= now))
    .sort((a, b) => new Date(b.publishedAt) - new Date(a.publishedAt));

  const depts = [...new Set(news.map((a) => a.departmentName).filter(Boolean))].sort();
  $("dept-filter").innerHTML += depts.map((d) => `<option>${escapeHtml(d)}</option>`).join("");

  render();
} catch (err) {
  $("list").innerHTML = errorState(err.message);
}

$("search").addEventListener("input", render);
$("dept-filter").addEventListener("change", render);

function render() {
  const text = $("search").value.trim().toLowerCase();
  const dept = $("dept-filter").value;

  const list = news
    .filter((a) => !dept || a.departmentName === dept)
    .filter((a) => !text || a.title.toLowerCase().includes(text) || a.content.toLowerCase().includes(text));

  $("list").innerHTML = list.length
    ? list
        .map(
          (a) => `
      <article class="list-item" style="align-items: flex-start" data-reveal>
        ${dateChip(a.publishedAt)}
        <div class="list-item__main">
          <div class="list-item__title" style="font-size: 1.05rem">${escapeHtml(a.title)}</div>
          <p class="info-card__desc" style="margin-top: 6px">${escapeHtml(a.content)}</p>
          <div class="list-item__meta" style="margin-top: 8px">
            ${a.departmentName ? `<span class="badge">${escapeHtml(a.departmentName)}</span>` : ""}
            ${a.officeNumber ? `<span>📍 Office ${escapeHtml(a.officeNumber)}</span>` : ""}
            ${a.publisherName ? `<span>👤 ${escapeHtml(a.publisherName)}</span>` : ""}
            ${a.expiredAt ? `<span>⏳ until ${formatDate(a.expiredAt)}</span>` : ""}
          </div>
        </div>
      </article>`
        )
        .join("")
    : text || dept
    ? emptyState("🔍", "No matches", "Try another search or department.")
    : emptyState("📣", "No announcements", "You're all caught up.");

  window.reveal($("list"));
}
