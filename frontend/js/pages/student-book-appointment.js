import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openModal } from "../components/modal.js";
import { showToast } from "../components/toast.js";
import { getStaffList } from "../api/staff.js";
import { getStaffTimeSlots } from "../api/timeslots.js";
import { bookAppointment, getBookedPlaces } from "../api/appointments.js";
import { getRating } from "../api/feedback.js";
import {
  escapeHtml, formatDate, formatTime, nextDateForSlot, toLocalIso,
  skeleton, emptyState, errorState, initials, avatarColor,
} from "../utils.js";

requireRole("Student");
renderNavbar();

const $ = (id) => document.getElementById(id);

// What the student has picked so far
const state = {
  staff: [],          // everyone, from the API
  selectedStaff: null,
  slots: [],
  selectedSlot: null,
  selectedDate: null, // the actual date of the chosen weekly slot
};

const ROLE_LABELS = {
  Doctor: "Doctor",
  TA: "Teaching Assistant",
  Professor: "Professor",
  TeachingAssistant: "Teaching Assistant",
  Advisor: "Academic Advisor",
  Employee: "Staff",
};

// ================= Step 1: staff =================

$("staff-grid").innerHTML = skeleton(6, "skeleton--card");

try {
  state.staff = await getStaffList();

  // Fill the department filter
  const departments = [...new Set(state.staff.map((s) => s.departmentName))].sort();
  $("department").innerHTML += departments
    .map((d) => `<option value="${escapeHtml(d)}">${escapeHtml(d)}</option>`)
    .join("");

  renderStaff();

  // Coming from a link like book-appointment.html?staffId=1 -> preselect
  const preselect = new URLSearchParams(location.search).get("staffId");
  if (preselect) selectStaff(Number(preselect));
} catch (err) {
  $("staff-grid").innerHTML = errorState(err.message);
}

$("search").addEventListener("input", renderStaff);
$("department").addEventListener("change", renderStaff);

function renderStaff() {
  const text = $("search").value.trim().toLowerCase();
  const dept = $("department").value;

  const list = state.staff.filter(
    (s) =>
      (!dept || s.departmentName === dept) &&
      (!text || s.name.toLowerCase().includes(text) || s.departmentName.toLowerCase().includes(text))
  );

  if (!list.length) {
    $("staff-grid").innerHTML = `<div style="grid-column: 1 / -1">${emptyState("🔍", "No one found", "Try another name or department.")}</div>`;
    return;
  }

  $("staff-grid").innerHTML = list
    .map(
      (s) => `
      <button type="button" class="person ${state.selectedStaff?.id === s.id ? "is-selected" : ""}" data-id="${s.id}" data-reveal>
        <div class="person__top">
          <span class="avatar avatar--lg ${avatarColor(s.name)}">${escapeHtml(initials(s.name))}</span>
          <div>
            <div class="person__name">${escapeHtml(s.name)}</div>
            <div class="person__role">${escapeHtml(ROLE_LABELS[s.role] ?? s.role)}</div>
          </div>
        </div>
        <p class="person__bio">${escapeHtml(s.bio ?? "")}</p>
        <div class="person__meta">
          <span class="badge">${escapeHtml(s.departmentName)}</span>
          <span class="badge">📍 ${escapeHtml(s.officeNumber ?? "-")}</span>
        </div>
      </button>`
    )
    .join("");

  window.reveal($("staff-grid"));
}

$("staff-grid").addEventListener("click", (e) => {
  const card = e.target.closest(".person");
  if (card) selectStaff(Number(card.dataset.id));
});

async function selectStaff(id) {
  const staff = state.staff.find((s) => s.id === id);
  if (!staff) return;

  state.selectedStaff = staff;
  state.selectedSlot = null;
  state.selectedDate = null;

  document.querySelectorAll(".person").forEach((p) =>
    p.classList.toggle("is-selected", Number(p.dataset.id) === id)
  );

  setStep(2);
  updateSummary();

  $("slots-section").hidden = false;
  $("slots-title").textContent = `Available times with ${staff.name}`;
  $("slots").innerHTML = skeleton(2);
  $("slots-section").scrollIntoView({ behavior: "smooth", block: "start" });

  try {
    const [slots, booked, rating] = await Promise.all([
      getStaffTimeSlots(id),
      getBookedPlaces(id),
      getRating(id).catch(() => null), // the rating is only extra information
    ]);
    state.slots = slots;
    state.booked = booked;
    if (rating?.totalFeedbacks) $("slots-title").textContent += ` · ★ ${rating.averageRating} (${rating.totalFeedbacks})`;
    renderSlots();
  } catch (err) {
    $("slots").innerHTML = errorState(err.message);
  }
}

// ================= Step 2: time slots =================

function renderSlots() {
  // Turn each weekly slot ("every Sunday 10:00") into its next real date
  const slots = state.slots
    .filter((s) => s.isActive)
    .map((s) => ({ ...s, date: nextDateForSlot(s.day, s.startTime) }))
    .sort((a, b) => a.date - b.date);

  if (!slots.length) {
    $("slots").innerHTML = emptyState("🕒", "No office hours", "This person hasn't published any time slots yet.");
    return;
  }

  // Group by date
  const groups = new Map();
  for (const s of slots) {
    const key = s.date.toDateString();
    if (!groups.has(key)) groups.set(key, []);
    groups.get(key).push(s);
  }

  $("slots").innerHTML = [...groups.values()]
    .map(
      (group) => `
      <div class="day-group" data-reveal>
        <div class="day-group__title">${formatDate(group[0].date, { weekday: "long", month: "short", day: "numeric" })}</div>
        <div class="slots">
          ${group
            .map((s) => {
              const day = toLocalIso(s.date).slice(0, 10);
              const taken = state.booked?.find((b) => b.timeSlotId === s.id && b.date === day)?.count ?? 0;
              const left = s.maxCapacity - taken;
              return `
                <button type="button" class="slot" data-id="${s.id}" ${left <= 0 ? "disabled" : ""}>
                  ${formatTime(s.startTime)} – ${formatTime(s.endTime)}
                  <small>${left <= 0 ? "Full" : `${left} spot${left === 1 ? "" : "s"} left`}</small>
                </button>`;
            })
            .join("")}
        </div>
      </div>`
    )
    .join("");

  // Remember the computed dates for when a slot is clicked
  state.slotDates = new Map(slots.map((s) => [s.id, s.date]));
  window.reveal($("slots"));
}

$("slots").addEventListener("click", (e) => {
  const btn = e.target.closest(".slot");
  if (!btn || btn.disabled) return;

  const id = Number(btn.dataset.id);
  state.selectedSlot = state.slots.find((s) => s.id === id);
  state.selectedDate = state.slotDates.get(id);

  document.querySelectorAll(".slot").forEach((s) => s.classList.toggle("is-selected", s === btn));

  setStep(3);
  updateSummary();
});

// ================= Step 3: confirm =================

function updateSummary() {
  const { selectedStaff: staff, selectedSlot: slot, selectedDate: date } = state;
  $("summary").classList.toggle("is-shown", !!slot);
  if (!slot) return;

  $("summary-staff").textContent = staff.name;
  $("summary-when").textContent = `${formatDate(date)} · ${formatTime(slot.startTime)}`;
  $("summary-where").textContent = slot.officeNumber ?? staff.officeNumber ?? "-";
}

$("confirm-btn").addEventListener("click", () => {
  const { selectedStaff: staff, selectedSlot: slot, selectedDate: date } = state;
  if (!slot) return;

  openModal({
    title: "Confirm your booking",
    body: `
      <p>You're booking office hours with <strong>${escapeHtml(staff.name)}</strong>.</p>
      <div class="note">
        📅 ${formatDate(date, { weekday: "long", month: "long", day: "numeric" })}<br />
        🕒 ${formatTime(slot.startTime)} – ${formatTime(slot.endTime)}<br />
        📍 Office ${escapeHtml(slot.officeNumber ?? staff.officeNumber ?? "-")}
      </div>
      <p class="hint">Your request will be <strong>Pending</strong> until it's approved.</p>`,
    confirmText: "Book it",
    onConfirm: async () => {
      try {
        await bookAppointment({
          staffId: staff.id,
          timeSlotId: slot.id,
          appointmentDate: toLocalIso(date),
        });
        showToast("Appointment requested!");
        setTimeout(() => (location.href = "/pages/student/my-appointments.html"), 900);
      } catch (err) {
        showToast(err.message, "error");
        return false; // keep the modal open
      }
    },
  });
});

function setStep(n) {
  [1, 2, 3].forEach((i) => {
    const step = $(`step-${i}`);
    step.classList.toggle("is-active", i === n);
    step.classList.toggle("is-done", i < n);
    step.querySelector(".step__num").textContent = i < n ? "✓" : i;
  });
}
