import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { openFormModal } from "../components/form-modal.js";
import { showToast } from "../components/toast.js";
import { getMyTimeSlots, createTimeSlot, updateTimeSlot, deleteTimeSlot } from "../api/timeslots.js";
import { getOffices } from "../api/offices.js";
import { escapeHtml, formatTime, toInputTime, errorState } from "../utils.js";

requireRole("Staff");
renderNavbar();

const $ = (id) => document.getElementById(id);
const DAYS = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
const today = DAYS[new Date().getDay()];

let slots = [];
let offices = [];

$("week").innerHTML = DAYS.map(() => `<div class="week__day"><div class="skeleton" style="height: 60px"></div></div>`).join("");

const [slotRes, officeRes] = await Promise.allSettled([getMyTimeSlots(), getOffices()]);
offices = officeRes.status === "fulfilled" ? officeRes.value : [];

if (slotRes.status === "fulfilled") {
  slots = slotRes.value;
  render();
} else {
  $("week").outerHTML = `<div id="week">${errorState(slotRes.reason.message)}</div>`;
}

function officeNumber(s) {
  return s.officeNumber || offices.find((o) => o.id === s.officeId)?.number || "-";
}

// The office used most often becomes the default for new slots
function usualOfficeId() {
  const counts = {};
  slots.forEach((s) => (counts[s.officeId] = (counts[s.officeId] ?? 0) + 1));
  return Number(Object.entries(counts).sort((a, b) => b[1] - a[1])[0]?.[0]) || null;
}

// ---------- Week board ----------
function render() {
  $("week").innerHTML = DAYS.map((day) => {
    const list = slots.filter((s) => s.day === day).sort((a, b) => a.startTime.localeCompare(b.startTime));
    return `
      <div class="week__day ${day === today ? "week__day--today" : ""}">
        <div class="week__name">${day.slice(0, 3)}<span class="week__count">${list.length || ""}</span></div>
        ${list
          .map((s) => {
            const full = s.booked >= s.maxCapacity;
            const cls = !s.isActive ? "slot-card--inactive" : full ? "slot-card--full" : "";
            return `
              <button class="slot-card ${cls}" data-slot="${s.id}">
                <div class="slot-card__time">${formatTime(s.startTime)} – ${formatTime(s.endTime)}</div>
                <div class="slot-card__meta">📍 ${escapeHtml(officeNumber(s))} · ${s.booked}/${s.maxCapacity} booked</div>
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
    : { day, startTime: "10:00", endTime: "10:30", maxCapacity: 3, officeId: usualOfficeId(), isActive: true };

  openFormModal({
    title: slot ? "Edit time slot" : "Add time slot",
    submitText: slot ? "Save changes" : "Add slot",
    intro: slot
      ? `<div class="note" style="margin: 0 0 16px; display: flex; justify-content: space-between; align-items: center; gap: 10px">
           <span>${slot.booked} of ${slot.maxCapacity} places booked for the next session.</span>
           <button type="button" class="btn btn--danger-ghost btn--sm" data-delete-slot="${slot.id}">Delete slot</button>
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
            (s) => s.id !== slot?.id && s.day === all.day &&
              all.startTime < toInputTime(s.endTime) && v > toInputTime(s.startTime)
          );
          return clash ? `Overlaps with ${formatTime(clash.startTime)} – ${formatTime(clash.endTime)}` : "";
        },
      },
      { name: "maxCapacity", label: "Students per slot", type: "number", required: true, half: true, min: 1, max: 50 },
      {
        name: "officeId", label: "Office", type: "select", numeric: true, required: true, half: true,
        options: offices.filter((o) => o.isActive).map((o) => ({ value: o.id, label: o.number })),
      },
      { name: "isActive", label: "Students can book this slot", type: "checkbox" },
    ],
    onSubmit: async (v) => {
      try {
        if (slot) {
          const saved = await updateTimeSlot(slot.id, v);
          Object.assign(slot, v, saved ?? {}, { id: slot.id, startTime: `${v.startTime}:00`, endTime: `${v.endTime}:00` });
          slot.officeNumber = offices.find((o) => o.id === slot.officeId)?.number ?? slot.officeNumber;
          showToast("Time slot updated");
        } else {
          const saved = await createTimeSlot(v);
          slots.push({
            booked: 0,
            ...v,
            ...(saved ?? {}),
            startTime: `${v.startTime}:00`,
            endTime: `${v.endTime}:00`,
            officeNumber: offices.find((o) => o.id === v.officeId)?.number,
          });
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
    title: "Delete this time slot?",
    body: `<p>${escapeHtml(slot.day)} ${formatTime(slot.startTime)} – ${formatTime(slot.endTime)} will be removed.
           ${slot.booked ? `<strong>${slot.booked} student(s)</strong> already booked it. Consider turning it off instead.` : ""}</p>`,
    confirmText: "Delete",
    danger: true,
    onConfirm: async () => {
      try {
        await deleteTimeSlot(slot.id);
        slots = slots.filter((s) => s.id !== slot.id);
        render();
        showToast("Time slot deleted");
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
