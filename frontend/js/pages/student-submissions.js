import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getMyRequirements, submitRequirement } from "../api/requirements.js";
import {
  escapeHtml, formatDate, formatTime, dueLabel, statusBadge, daysUntil,
  skeleton, emptyState, errorState, setupTabs, toLocalIso,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

let requirements = [];
let currentTab = "todo";

// todo      = not submitted yet
// submitted = submitted, waiting for a grade
// graded    = has a grade
function tabOf(r) {
  if (!r.submission) return "todo";
  return r.submission.grade != null ? "graded" : "submitted";
}

$("list").innerHTML = skeleton(4);

try {
  requirements = await getMyRequirements();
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
  for (const tab of ["todo", "submitted", "graded"]) {
    $(`count-${tab}`).textContent = requirements.filter((r) => tabOf(r) === tab).length;
  }

  const text = $("search").value.trim().toLowerCase();
  const list = requirements
    .filter((r) => tabOf(r) === currentTab)
    .filter(
      (r) =>
        !text ||
        r.title.toLowerCase().includes(text) ||
        (r.courseName ?? "").toLowerCase().includes(text)
    )
    .sort((a, b) =>
      currentTab === "todo"
        ? new Date(a.dueDate) - new Date(b.dueDate)
        : new Date(b.submission.submissionDate) - new Date(a.submission.submissionDate)
    );

  if (!list.length) {
    const messages = {
      todo: ["🎉", "Nothing to submit", "You're all caught up."],
      submitted: ["📤", "Nothing waiting for a grade", "Work you submit will show here until it's graded."],
      graded: ["📊", "No grades yet", "Graded work and feedback will appear here."],
    };
    $("list").innerHTML = text
      ? emptyState("🔍", "No matches", "Try a different search.")
      : emptyState(...messages[currentTab]);
    window.reveal($("list"));
    return;
  }

  $("list").innerHTML = list.map(row).join("");
  window.reveal($("list"));
}

function row(r) {
  const tab = tabOf(r);
  const s = r.submission;
  const due = dueLabel(r.dueDate);
  const canEdit = tab !== "graded" && daysUntil(r.dueDate) >= 0;

  let right = "";
  if (tab === "todo") {
    right = `
      <span class="badge badge--todo">Not submitted</span>
      <button class="btn btn--primary btn--sm" data-submit="${r.id}">Submit</button>`;
  } else if (tab === "submitted") {
    right = `
      ${statusBadge(s.status)}
      ${canEdit ? `<button class="btn btn--secondary btn--sm" data-submit="${r.id}">Resubmit</button>` : ""}`;
  } else {
    right = `
      ${statusBadge(s.status)}
      <span class="grade">${s.grade}<small>/100</small></span>`;
  }

  return `
    <div class="list-item" style="align-items: flex-start" data-reveal>
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(r.title)}</div>
        <div class="list-item__meta">
          <span>📘 ${escapeHtml(r.courseName ?? "-")}</span>
          <span>👤 ${escapeHtml(r.staffName ?? "")}</span>
          ${tab === "todo"
            ? `<span class="due ${due.cls}">⏰ ${due.text}</span>`
            : `<span>📤 Submitted ${formatDate(s.submissionDate)} at ${formatTime(s.submissionDate)}</span>`}
        </div>
        ${r.description ? `<p class="info-card__desc" style="margin-top: 8px">${escapeHtml(r.description)}</p>` : ""}
        ${s?.filePath ? `<p class="hint">🔗 <a href="${escapeHtml(s.filePath)}" target="_blank" rel="noopener">Your submitted file</a></p>` : ""}
        ${s?.feedback ? `<div class="note">💬 ${escapeHtml(s.feedback)}</div>` : ""}
      </div>
      <div class="list-item__actions">${right}</div>
    </div>`;
}

// Submit / Resubmit
$("list").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-submit]");
  if (!btn) return;

  const req = requirements.find((r) => r.id === Number(btn.dataset.submit));
  const due = dueLabel(req.dueDate);

  openModal({
    title: req.submission ? "Resubmit your work" : "Submit your work",
    body: `
      <p><strong>${escapeHtml(req.title)}</strong> · <span class="due ${due.cls}">${due.text}</span></p>
      <div class="form-group" style="margin-top: 16px">
        <label class="label" for="file-link">Link to your file</label>
        <input class="input" id="file-link" type="url" placeholder="https://drive.google.com/…"
               value="${escapeHtml(req.submission?.filePath ?? "")}" />
        <p class="hint">Upload your file to Google Drive or OneDrive, set it to "anyone with the link", and paste the link here.</p>
      </div>`,
    confirmText: req.submission ? "Resubmit" : "Submit",
    onConfirm: async (modal) => {
      const input = modal.querySelector("#file-link");
      const link = input.value.trim();

      if (!/^https?:\/\/\S+$/.test(link)) {
        input.classList.add("is-invalid");
        input.focus();
        showToast("Please paste a valid link (starting with https://)", "error");
        return false;
      }

      try {
        await submitRequirement({ requirementId: req.id, filePath: link });
        req.submission = {
          ...(req.submission ?? {}),
          status: "Submitted",
          submissionDate: toLocalIso(new Date()),
          filePath: link,
          grade: null,
          feedback: null,
        };
        render();
        showToast("Submitted! Find it in the Submitted tab.");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
