import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openFormModal } from "../components/form-modal.js";
import { showToast } from "../components/toast.js";
import { getStaffSubmissions, gradeSubmission } from "../api/submissions.js";
import {
  escapeHtml, formatDate, formatTime, statusBadge, initials, avatarColor,
  skeleton, emptyState, errorState, setupTabs,
} from "../utils.js";

requireRole("Staff");
renderNavbar();

const $ = (id) => document.getElementById(id);

let submissions = [];
let currentTab = "review";

const tabOf = (s) => (s.grade == null ? "review" : "graded");
const isLate = (s) => s.dueDate && new Date(s.submissionDate) > new Date(s.dueDate);

$("list").innerHTML = skeleton(4);

try {
  submissions = await getStaffSubmissions();

  // Course filter options
  const courses = [...new Set(submissions.map((s) => s.courseName).filter(Boolean))].sort();
  $("course-filter").innerHTML += courses.map((c) => `<option>${escapeHtml(c)}</option>`).join("");

  render();
} catch (err) {
  $("list").innerHTML = errorState(err.message);
}

setupTabs($("tabs"), (tab) => {
  currentTab = tab;
  render();
});
$("search").addEventListener("input", render);
$("course-filter").addEventListener("change", render);

function render() {
  $("count-review").textContent = submissions.filter((s) => tabOf(s) === "review").length;
  $("count-graded").textContent = submissions.filter((s) => tabOf(s) === "graded").length;

  const text = $("search").value.trim().toLowerCase();
  const course = $("course-filter").value;

  const list = submissions
    .filter((s) => tabOf(s) === currentTab)
    .filter((s) => !course || s.courseName === course)
    .filter((s) => !text || s.studentName.toLowerCase().includes(text) || s.requirementTitle.toLowerCase().includes(text))
    .sort((a, b) =>
      currentTab === "review"
        ? new Date(a.submissionDate) - new Date(b.submissionDate) // oldest first: fair queue
        : new Date(b.submissionDate) - new Date(a.submissionDate)
    );

  if (!list.length) {
    $("list").innerHTML =
      text || course
        ? emptyState("🔍", "No matches", "Try another search or course.")
        : currentTab === "review"
        ? emptyState("✅", "Nothing to review", "New submissions from your students will show up here.")
        : emptyState("📊", "Nothing graded yet", "Submissions you grade move here.");
    window.reveal($("list"));
    return;
  }

  $("list").innerHTML = list.map(row).join("");
  window.reveal($("list"));
}

function row(s) {
  const graded = s.grade != null;
  return `
    <div class="list-item" style="align-items: flex-start" data-reveal>
      <span class="avatar ${avatarColor(s.studentName)}">${escapeHtml(initials(s.studentName))}</span>
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(s.studentName)}</div>
        <div class="list-item__meta">
          <span>📝 ${escapeHtml(s.requirementTitle)}</span>
          ${s.courseName ? `<span>📘 ${escapeHtml(s.courseName)}</span>` : ""}
          <span>📤 ${formatDate(s.submissionDate)} at ${formatTime(s.submissionDate)}</span>
          ${isLate(s) ? `<span class="badge badge--late">Late</span>` : ""}
        </div>
        ${s.filePath ? `<p class="hint">🔗 <a href="${escapeHtml(s.filePath)}" target="_blank" rel="noopener">Open submitted file</a></p>` : ""}
        ${s.feedback ? `<div class="note">💬 ${escapeHtml(s.feedback)}</div>` : ""}
      </div>
      <div class="list-item__actions">
        ${graded ? `${statusBadge(s.status)}<span class="grade">${s.grade}<small>/100</small></span>` : ""}
        <button class="btn ${graded ? "btn--secondary" : "btn--primary"} btn--sm" data-grade="${s.id}">${graded ? "Edit grade" : "Grade"}</button>
      </div>
    </div>`;
}

$("list").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-grade]");
  if (!btn) return;
  const s = submissions.find((x) => x.id === Number(btn.dataset.grade));

  openFormModal({
    title: `Grade · ${s.studentName}`,
    submitText: "Save grade",
    intro: `<p style="margin-bottom: 14px"><strong>${escapeHtml(s.requirementTitle)}</strong>${s.filePath ? ` · <a href="${escapeHtml(s.filePath)}" target="_blank" rel="noopener">open file ↗</a>` : ""}</p>`,
    values: {
      grade: s.grade,
      status: s.grade != null ? s.status : isLate(s) ? "Late" : "Approved",
      feedback: s.feedback,
    },
    fields: [
      { name: "grade", label: "Grade (out of 100)", type: "number", required: true, half: true, min: 0, max: 100 },
      {
        name: "status", label: "Decision", type: "select", required: true, half: true,
        options: [
          { value: "Approved", label: "Approved" },
          { value: "Late", label: "Accepted (late)" },
          { value: "Rejected", label: "Rejected" },
        ],
      },
      { name: "feedback", label: "Feedback for the student", type: "textarea", placeholder: "What was good? What should they fix?" },
    ],
    onSubmit: async (v) => {
      try {
        await gradeSubmission(s.id, v);
        Object.assign(s, v);
        render();
        showToast(`Graded ${s.studentName}: ${v.grade}/100`);
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
