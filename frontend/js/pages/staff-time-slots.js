import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { openFormModal } from "../components/form-modal.js";
import { showToast } from "../components/toast.js";
import { getMyTimeSlots, createTimeSlot, updateTimeSlot, deleteTimeSlot } from "../api/timeslots.js";
import { escapeHtml, formatTime, toInputTime, errorState } from "../utils.js";

requireRole("Staff");
renderNavbar();

const $ = (id) => document.getElementById(id);
const DAYS = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
const today = DAYS[new Date().getDay()];

let slots = [];

$("week").innerHTML = DAYS.map(() => `<div class="week__day"><div class="skeleton" style="height: 60px"></div></div>`).join("");

try {
  slots = await getMyTimeSlots();
  render();
} catch (err) {
  $("week").outerHTML = `<div id="week">${errorState(err.message)}</div>`;
}

// Slots always use the staff member's own office (the backend sets it)

// ---------- Week board ----------
function render() {
  $("week").innerHTML = DAYS.map((day) => {
    const list = slots.filter((s) => s.day === day).sort((a, b) => a.startTime.localeCompare(b.startTime));
    return `
      <div class="week__day ${day === today ? "week__day--today" : ""}">
        <div class="week__name">${day.slice(0, 3)}<span class="week__count">${list.length || ""}</span></div>
        ${list
          .map((s) => {
            const cls = s.isActive ? "" : "slot-card--inactive";
            return `
              <button class="slot-card ${cls}" data-slot="${s.id}">
                <div class="slot-card__time">${formatTime(s.startTime)} – ${formatTime(s.endTime)}</div>
                <div class="slot-card__meta">📍 ${escapeHtml(s.officeNumber || "-")} · up to ${s.maxCapacity}${s.isActive ? "" : " · off"}</div>
              </button>`;
          })
          .join("")}
        <button class="week__add" data-add-day="${day}">+ Add</button>
      </div>`;
  }).join("");
}

$("add-slot").addEventListener("click", () => openEditor(null, today));

$("week").addEventListener("click", (e) => {
  const card = e.target.closest("[data-slot]");
  const add = e.target.closest("[data-add-day]");
  if (card) openEditor(slots.find((s) => s.id === Number(card.dataset.slot)));
  if (add) openEditor(null, add.dataset.addDay);
});

// ---------- Add / edit ----------
function openEditor(slot, day) {
  const values = slot
    ? { ...slot, startTime: toInputTime(slot.startTime), endTime: toInputTime(slot.endTime) }
    : { day, startTime: "10:00", endTime: "10:30", maxCapacity: 3, isActive: true };

  openFormModal({
    title: slot ? "Edit time slot" : "Add time slot",
    submitText: slot ? "Save changes" : "Add slot",
    intro: slot
      ? `<div class="note" style="margin: 0 0 16px; display: flex; justify-content: space-between; align-items: center; gap: 10px">
           <span>Office ${escapeHtml(slot.officeNumber || "-")}. Turned-off slots stay on your board so you can turn them back on.</span>
           ${slot.isActive ? `<button type="button" class="btn btn--danger-ghost btn--sm" data-delete-slot="${slot.id}">Turn off</button>` : ""}
         </div>`
      : "",
    values,
    fields: [
      { name: "day", label: "Day", type: "select", required: true, options: DAYS.map((d) => ({ value: d, label: d })) },
      { name: "startTime", label: "Starts", type: "time", required: true, half: true },
      {
        name: "endTime", label: "Ends", type: "time", required: true, half: true,
        validate: (v, all) => {
          if (all.startTime && v <= all.startTime) return "Must be after the start time";
          const clash = slots.find(
            (s) => s.id !== slot?.id && s.isActive && s.day === all.day &&
              all.startTime < toInputTime(s.endTime) && v > toInputTime(s.startTime)
          );
          return clash ? `Overlaps with ${formatTime(clash.startTime)} – ${formatTime(clash.endTime)}` : "";
        },
      },
      { name: "maxCapacity", label: "Students per slot", type: "number", required: true, half: true, min: 1, max: 100 },
      // A new slot always starts on; the backend can only turn a slot back on when editing
      ...(slot ? [{ name: "isActive", label: "Students can book this slot", type: "checkbox" }] : []),
    ],
    onSubmit: async (v) => {
      try {
        if (slot) {
          const saved = await updateTimeSlot(slot.id, v);
          Object.assign(slot, saved ?? { ...v, startTime: `${v.startTime}:00`, endTime: `${v.endTime}:00` });
          showToast("Time slot updated");
        } else {
          const saved = await createTimeSlot(v);
          slots = saved ? [...slots, saved] : await getMyTimeSlots();
          showToast(`Added ${v.day} ${formatTime(v.startTime)}`);
        }
        render();
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
}

// "Delete slot" button inside the edit popup
document.addEventListener("click", (e) => {
  const btn = e.target.closest("[data-delete-slot]");
  if (!btn) return;
  const slot = slots.find((s) => s.id === Number(btn.dataset.deleteSlot));

  // close the edit popup first
  btn.closest(".modal-backdrop").querySelector("[data-close]").click();

  openModal({
    title: "Turn off this time slot?",
    body: `<p>Students won't be able to book ${escapeHtml(slot.day)} ${formatTime(slot.startTime)} – ${formatTime(slot.endTime)}.
           You can turn it back on by editing it.</p>`,
    confirmText: "Turn off",
    danger: true,
    onConfirm: async () => {
      try {
        await deleteTimeSlot(slot.id);
        slot.isActive = false;
        render();
        showToast("Time slot turned off");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
