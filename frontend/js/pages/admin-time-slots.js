// Admin: every staff member with their weekly time slots. Any slot can be turned off or back on.
import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getAllTimeSlots, updateTimeSlot, deleteTimeSlot } from "../api/timeslots.js";
import { getStaffList } from "../api/staff.js";
import { escapeHtml, formatTime, initials, avatarColor, skeleton, emptyState, errorState } from "../utils.js";

requireRole("Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);
const DAYS = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
const POSITION_LABELS = { Doctor: "Doctor", TA: "Teaching Assistant" };

let staff = [];
let slots = [];

$("staff").innerHTML = skeleton(4, "skeleton--card");

try {
  [staff, slots] = await Promise.all([getStaffList({ activeOnly: false }), getAllTimeSlots()]);
  const departments = [...new Set(staff.map((s) => s.departmentName).filter(Boolean))].sort();
  $("department").innerHTML += departments.map((d) => `<option value="${escapeHtml(d)}">${escapeHtml(d)}</option>`).join("");
  render();
} catch (err) {
  $("staff").innerHTML = `<div style="grid-column: 1 / -1">${errorState(err.message)}</div>`;
}

$("search").addEventListener("input", render);
$("department").addEventListener("change", render);

function byWeek(a, b) {
  return DAYS.indexOf(a.day) - DAYS.indexOf(b.day) || a.startTime.localeCompare(b.startTime);
}

function slotRow(s) {
  return `
    <div class="list-item list-item--compact">
      <div class="list-item__main">
        <div class="list-item__title">${escapeHtml(s.day)} · ${formatTime(s.startTime)} – ${formatTime(s.endTime)}</div>
        <div class="list-item__meta"><span>📍 ${escapeHtml(s.officeNumber || "-")}</span><span>Up to ${s.maxCapacity} students</span></div>
      </div>
      <div class="list-item__actions">
        <span class="dot ${s.isActive ? "dot--on" : "dot--off"}">${s.isActive ? "On" : "Off"}</span>
        <button class="btn ${s.isActive ? "btn--danger-ghost" : "btn--secondary"} btn--sm" data-toggle="${s.id}">${s.isActive ? "Turn off" : "Turn on"}</button>
      </div>
    </div>`;
}

function render() {
  const text = $("search").value.trim().toLowerCase();
  const dept = $("department").value;
  const list = staff.filter(
    (p) => (!dept || p.departmentName === dept) &&
      (!text || `${p.name} ${p.departmentName}`.toLowerCase().includes(text))
  );

  if (!list.length) {
    $("staff").innerHTML = `<div style="grid-column: 1 / -1">${emptyState("🔍", "No one found", "Try another name or department.")}</div>`;
    return;
  }

  $("staff").innerHTML = list
    .map((p) => {
      const mine = slots.filter((s) => s.staffId === p.id).sort(byWeek);
      const on = mine.filter((s) => s.isActive).length;
      return `
        <section class="panel section" data-reveal>
          <div class="cell-person" style="margin-bottom: 14px">
            <span class="avatar ${avatarColor(p.name)}">${escapeHtml(initials(p.name))}</span>
            <div>
              <div class="cell-main">${escapeHtml(p.name)}${p.isActive ? "" : ` <span class="badge">Disabled</span>`}</div>
              <div class="cell-sub">${escapeHtml(POSITION_LABELS[p.role] ?? p.role)} · ${escapeHtml(p.departmentName || "-")} · ${on} of ${mine.length} slot${mine.length === 1 ? "" : "s"} on</div>
            </div>
          </div>
          ${mine.length ? `<div class="list">${mine.map(slotRow).join("")}</div>` : `<p class="hint">No time slots yet.</p>`}
        </section>`;
    })
    .join("");
  window.reveal($("staff"));
}

$("staff").addEventListener("click", (e) => {
  const btn = e.target.closest("[data-toggle]");
  if (!btn) return;
  const slot = slots.find((s) => s.id === Number(btn.dataset.toggle));
  const owner = staff.find((p) => p.id === slot.staffId)?.name ?? slot.staffName;
  const when = `${slot.day} ${formatTime(slot.startTime)} – ${formatTime(slot.endTime)}`;

  if (!slot.isActive) return turnOn(slot, btn);

  openModal({
    title: "Turn off this time slot?",
    body: `<p>Students won't be able to book <strong>${escapeHtml(owner)}</strong> on ${escapeHtml(when)}. You can turn it back on later.</p>`,
    confirmText: "Turn off",
    danger: true,
    onConfirm: async () => {
      try {
        await deleteTimeSlot(slot.id); // the backend turns the slot off instead of deleting it
        slot.isActive = false;
        render();
        showToast(`${when} turned off`);
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});

async function turnOn(slot, btn) {
  btn.disabled = true;
  try {
    await updateTimeSlot(slot.id, { ...slot, isActive: true }, { refresh: false });
    slot.isActive = true;
    render();
    showToast(`${slot.day} ${formatTime(slot.startTime)} turned on`);
  } catch (err) {
    showToast(err.message, "error");
    btn.disabled = false;
  }
}
