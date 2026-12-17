import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { openFormModal } from "../components/form-modal.js";
import { showToast } from "../components/toast.js";
import { getStaffMeetings, createMeeting, updateMeeting, cancelMeeting } from "../api/meetings.js";
import { getMeetingRequirements, createRequirement, deleteRequirement } from "../api/requirements.js";
import { getOffices } from "../api/offices.js";
import { getCourses } from "../api/courses.js";
import { getStudents } from "../api/users.js";
import {
  escapeHtml, formatDate, formatTime, statusBadge, dueLabel, toInputDateTime,
  skeleton, emptyState, errorState, setupTabs,
} from "../utils.js";

requireRole("Staff");
renderNavbar();

const $ = (id) => document.getElementById(id);

let meetings = [];
let currentTab = "upcoming";

$("grid").innerHTML = skeleton(3, "skeleton--card");

const [meetRes, officeRes, courseRes, studentRes] = await Promise.allSettled([
  getStaffMeetings(),
  getOffices(),
  getCourses(),
  getStudents(),
]);
const offices = officeRes.status === "fulfilled" ? officeRes.value : [];
const courses = courseRes.status === "fulfilled" ? courseRes.value : [];
const students = studentRes.status === "fulfilled" ? studentRes.value : [];

// Fill in names the backend might not send back after a create / update
function decorate(m) {
  m.officeNumber ??= offices.find((o) => o.id === m.officeId)?.number ?? null;
  m.courseName ??= courses.find((c) => c.id === m.courseId)?.name ?? null;
  return m;
}

if (meetRes.status === "fulfilled") {
  meetings = meetRes.value.map(decorate);
  render();
} else {
  $("grid").innerHTML = `<div style="grid-column: 1 / -1">${errorState(meetRes.reason.message)}</div>`;
}

function tabOf(m) {
  return m.status === "Scheduled" && new Date(m.endTime) >= new Date() ? "upcoming" : "past";
}

setupTabs($("tabs"), (tab) => {
  currentTab = tab;
  render();
});
$("search").addEventListener("input", render);

// ---------- Cards ----------
function render() {
  $("count-upcoming").textContent = meetings.filter((m) => tabOf(m) === "upcoming").length;
  $("count-past").textContent = meetings.filter((m) => tabOf(m) === "past").length;

  const text = $("search").value.trim().toLowerCase();
  const list = meetings
    .filter((m) => tabOf(m) === currentTab)
    .filter((m) => !text || m.title.toLowerCase().includes(text) || (m.courseName ?? "").toLowerCase().includes(text))
    .sort((a, b) =>
      currentTab === "upcoming" ? new Date(a.startTime) - new Date(b.startTime) : new Date(b.startTime) - new Date(a.startTime)
    );

  if (!list.length) {
    const empty = text
      ? emptyState("🔍", "No matches", "Try a different search.")
      : currentTab === "upcoming"
      ? emptyState("👥", "No upcoming meetings", "Create one and invite your students.",
          `<button class="btn btn--primary btn--sm" data-new>+ New meeting</button>`)
      : emptyState("📚", "No past meetings", "Finished and cancelled meetings appear here.");
    $("grid").innerHTML = `<div style="grid-column: 1 / -1">${empty}</div>`;
    window.reveal($("grid"));
    return;
  }

  $("grid").innerHTML = list.map(card).join("");
  window.reveal($("grid"));
}

function card(m) {
  const upcoming = tabOf(m) === "upcoming";
  const where = m.onlineLink
    ? `<div class="info-row"><span>💻</span><span><a href="${escapeHtml(m.onlineLink)}" target="_blank" rel="noopener">Online link</a></span></div>`
    : `<div class="info-row"><span>📍</span><span>Office ${escapeHtml(m.officeNumber ?? "-")}</span></div>`;

  return `
    <article class="info-card" data-reveal>
      <div class="info-card__top">
        <h3 class="info-card__title">${escapeHtml(m.title)}</h3>
        ${upcoming ? "" : statusBadge(m.status)}
      </div>
      ${m.description ? `<p class="info-card__desc">${escapeHtml(m.description)}</p>` : ""}
      <div class="info-rows">
        <div class="info-row"><span>📅</span><span>${formatDate(m.startTime, { weekday: "long", month: "short", day: "numeric" })}</span></div>
        <div class="info-row"><span>🕒</span><span>${formatTime(m.startTime)} – ${formatTime(m.endTime)}</span></div>
        ${where}
        ${m.courseName ? `<div class="info-row"><span>📘</span><span>${escapeHtml(m.courseName)}</span></div>` : ""}
        <div class="info-row"><span>🎓</span><span>${m.attendeeIds.length} student${m.attendeeIds.length === 1 ? "" : "s"} invited</span></div>
      </div>
      <div class="info-card__footer">
        <button class="btn btn--secondary btn--sm" data-reqs="${m.id}">📝 Requirements (${m.requirementsCount})</button>
        ${upcoming
          ? `<span>
               <button class="icon-btn" data-edit="${m.id}" title="Edit" aria-label="Edit">✏️</button>
               <button class="icon-btn icon-btn--danger" data-cancel="${m.id}" title="Cancel meeting" aria-label="Cancel meeting">✕</button>
             </span>`
          : ""}
      </div>
    </article>`;
}

$("add-meeting").addEventListener("click", () => openEditor(null));

$("grid").addEventListener("click", (e) => {
  const find = (attr) => meetings.find((m) => m.id === Number(e.target.closest(`[${attr}]`).getAttribute(attr)));
  if (e.target.closest("[data-new]")) openEditor(null);
  if (e.target.closest("[data-edit]")) openEditor(find("data-edit"));
  if (e.target.closest("[data-reqs]")) openRequirements(find("data-reqs"));
  if (e.target.closest("[data-cancel]")) confirmCancel(find("data-cancel"));
});

// ---------- Create / edit meeting ----------
function openEditor(meeting) {
  openFormModal({
    title: meeting ? "Edit meeting" : "New meeting",
    submitText: meeting ? "Save changes" : "Create meeting",
    values: meeting
      ? { ...meeting, startTime: toInputDateTime(meeting.startTime), endTime: toInputDateTime(meeting.endTime) }
      : {},
    fields: [
      { name: "title", label: "Title", required: true, placeholder: "Graduation project kickoff" },
      { name: "description", label: "Description", type: "textarea", placeholder: "What will you cover? What should students bring?" },
      { name: "startTime", label: "Starts", type: "datetime-local", required: true, half: true },
      {
        name: "endTime", label: "Ends", type: "datetime-local", required: true, half: true,
        validate: (v, all) => (all.startTime && v <= all.startTime ? "Must be after the start" : ""),
      },
      {
        name: "officeId", label: "Office", type: "select", numeric: true, half: true, placeholder: "No office (online)",
        options: offices.filter((o) => o.isActive).map((o) => ({ value: o.id, label: `${o.number} · ${o.location}` })),
      },
      {
        name: "onlineLink", label: "Online link", type: "url", half: true, placeholder: "https://meet.google.com/…",
        validate: (v, all) => (!v && !all.officeId ? "Choose an office or add an online link" : ""),
      },
      {
        name: "courseId", label: "Course (optional)", type: "select", numeric: true, placeholder: "Not linked to a course",
        options: courses.filter((c) => c.isActive).map((c) => ({ value: c.id, label: `${c.code} · ${c.name}` })),
      },
      {
        name: "attendeeIds", label: "Invite students", type: "checklist", numeric: true, required: true,
        options: students.map((s) => ({ value: s.id, label: s.name, sub: s.academicLevel })),
      },
    ],
    onSubmit: async (v) => {
      try {
        if (meeting) {
          const saved = await updateMeeting(meeting.id, v);
          const keep = { id: meeting.id, status: meeting.status, requirementsCount: meeting.requirementsCount };
          Object.assign(meeting, v, saved ?? {}, keep, { officeNumber: undefined, courseName: undefined });
          decorate(meeting);
          showToast("Meeting updated");
        } else {
          const saved = await createMeeting(v);
          meetings.push(decorate({ status: "Scheduled", requirementsCount: 0, ...v, ...(saved ?? {}), attendeeIds: v.attendeeIds }));
          showToast(`Meeting created. ${v.attendeeIds.length} student(s) invited.`);
        }
        render();
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
}

// ---------- Cancel meeting ----------
function confirmCancel(m) {
  openModal({
    title: "Cancel this meeting?",
    body: `<p><strong>${escapeHtml(m.title)}</strong> on ${formatDate(m.startTime, { weekday: "long", month: "long", day: "numeric" })}. Invited students will be notified.</p>`,
    confirmText: "Cancel meeting",
    cancelText: "Keep it",
    danger: true,
    onConfirm: async () => {
      try {
        await cancelMeeting(m.id);
        meetings = meetings.filter((x) => x.id !== m.id);
        render();
        showToast("Meeting cancelled");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
}

// ---------- Requirements of one meeting ----------
function openRequirements(m) {
  const { element } = openModal({
    title: `Requirements · ${m.title}`,
    wide: true,
    confirmText: "Done",
    cancelText: "Close",
    body: `
      <p class="subhead">Current requirements</p>
      <div class="mini-list" data-req-list>${skeleton(2)}</div>

      <p class="subhead">Add a requirement</p>
      <form class="form-grid" data-req-form novalidate>
        <div class="form-group form-group--full">
          <label class="label" for="req-title">Title <span class="req">*</span></label>
          <input class="input" id="req-title" placeholder="Project proposal" />
        </div>
        <div class="form-group">
          <label class="label" for="req-due">Due date <span class="req">*</span></label>
          <input class="input" id="req-due" type="datetime-local" />
        </div>
        <div class="form-group form-group--full">
          <label class="label" for="req-desc">Description <span class="req">*</span></label>
          <textarea class="textarea" id="req-desc" style="min-height: 80px" placeholder="What exactly should students submit?"></textarea>
        </div>
        <div class="form-group form-group--full">
          <button type="submit" class="btn btn--primary btn--sm" data-req-add><span class="btn__spinner"></span><span class="btn__text">+ Add requirement</span></button>
        </div>
      </form>`,
  });

  const listEl = element.querySelector("[data-req-list]");
  let reqs = [];

  const draw = () => {
    listEl.innerHTML = reqs.length
      ? reqs
          .sort((a, b) => new Date(a.dueDate) - new Date(b.dueDate))
          .map((r) => {
            const due = dueLabel(r.dueDate);
            return `
            <div class="mini-item">
              <div class="mini-item__main">
                <div class="mini-item__title">${escapeHtml(r.title)}</div>
                <div class="mini-item__meta"><span class="due ${due.cls}">${due.text}</span>${r.description ? ` · ${escapeHtml(r.description)}` : ""}</div>
              </div>
              <button type="button" class="icon-btn icon-btn--danger" data-req-del="${r.id}" title="Delete" aria-label="Delete">✕</button>
            </div>`;
          })
          .join("")
      : `<p class="hint">No requirements yet. Add the first one below.</p>`;
    m.requirementsCount = reqs.length;
    render();
  };

  getMeetingRequirements(m.id)
    .then((list) => {
      reqs = list;
      draw();
    })
    .catch((err) => (listEl.innerHTML = `<p class="hint" style="color: var(--danger)">${escapeHtml(err.message)}</p>`));

  // Add
  element.querySelector("[data-req-form]").addEventListener("submit", async (e) => {
    e.preventDefault();
    const title = element.querySelector("#req-title");
    const due = element.querySelector("#req-due");
    const desc = element.querySelector("#req-desc");

    title.classList.toggle("is-invalid", !title.value.trim());
    due.classList.toggle("is-invalid", !due.value);
    desc.classList.toggle("is-invalid", !desc.value.trim());
    if (!title.value.trim() || !due.value || !desc.value.trim()) return showToast("Title, due date and description are required", "error");

    const btn = element.querySelector("[data-req-add]");
    btn.classList.add("is-loading");
    btn.disabled = true;
    try {
      const values = { title: title.value.trim(), description: desc.value.trim(), dueDate: due.value, meetingId: m.id };
      const saved = await createRequirement(values);
      reqs.push({ ...values, ...(saved ?? {}), id: saved?.id ?? Date.now() });
      draw();
      e.target.reset();
      showToast("Requirement added. Invited students can submit now.");
    } catch (err) {
      showToast(err.message, "error");
    } finally {
      btn.classList.remove("is-loading");
      btn.disabled = false;
    }
  });

  // Delete
  listEl.addEventListener("click", async (e) => {
    const btn = e.target.closest("[data-req-del]");
    if (!btn) return;
    const id = Number(btn.dataset.reqDel);
    btn.disabled = true;
    try {
      await deleteRequirement(id);
      reqs = reqs.filter((r) => r.id !== id);
      draw();
      showToast("Requirement deleted");
    } catch (err) {
      showToast(err.message, "error");
      btn.disabled = false;
    }
  });
}
