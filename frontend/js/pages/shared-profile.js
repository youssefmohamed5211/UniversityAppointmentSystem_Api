import { requireRole, getRole, updateName } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { showToast } from "../components/toast.js";
import { getProfile, updateProfile, changePassword } from "../api/profile.js";
import { escapeHtml, initials, avatarColor, shortDate, errorState } from "../utils.js";

requireRole("Student", "Staff", "Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);
const role = getRole();
const ROLE_LABELS = { Student: "Student", Staff: "Staff member", Administrator: "Administrator" };

let profile;

try {
  profile = await getProfile();
  renderCard();
  renderDetailsForm();
} catch (err) {
  $("profile-card").innerHTML = errorState(err.message);
  $("details-form").innerHTML = "";
}

// ---------- Left card ----------
function renderCard() {
  const name = `${profile.firstName} ${profile.lastName}`.trim();
  const facts = [["Member since", shortDate(profile.createdAt)]];

  if (role === "Student") {
    facts.push(["Academic level", profile.academicLevel || "-"]);
    facts.push(["GPA", profile.gpa != null ? Number(profile.gpa).toFixed(2) : "-"]);
    facts.push(["Nationality", profile.nationality || "-"]);
    if (profile.dateOfBirth) facts.push(["Date of birth", shortDate(profile.dateOfBirth)]);
  }
  if (role === "Staff") {
    facts.push(["Office", profile.officeNumber || "-"]);
    facts.push(["Department", profile.departmentName || "-"]);
  }

  $("profile-card").innerHTML = `
    <span class="avatar avatar--xl ${avatarColor(name)}">${escapeHtml(initials(name) || "?")}</span>
    <div class="profile-card__name">${escapeHtml(name)}</div>
    <div class="profile-card__email">${escapeHtml(profile.email)}</div>
    <span class="badge badge--${role.toLowerCase()}" style="margin-top: 6px">${ROLE_LABELS[role]}</span>
    <div class="facts">
      ${facts.map(([k, v]) => `<div class="fact"><span>${k}</span><span>${escapeHtml(v)}</span></div>`).join("")}
    </div>`;
}

// ---------- Details form ----------
function input(id, label, value, { type = "text", full = false, readonly = false, hint = "" } = {}) {
  return `
    <div class="form-group ${full ? "form-group--full" : ""}">
      <label class="label" for="${id}">${label}</label>
      <input class="input" id="${id}" type="${type}" value="${escapeHtml(value ?? "")}" ${readonly ? "readonly style='background: var(--bg)'" : ""} />
      ${hint ? `<p class="hint">${hint}</p>` : ""}
      <small class="field-msg"></small>
    </div>`;
}

function renderDetailsForm() {
  $("details-form").innerHTML = `
    ${input("first-name", "First name", profile.firstName)}
    ${input("last-name", "Last name", profile.lastName)}
    ${input("email", "Email", profile.email, { full: true, readonly: true, hint: "Ask an administrator to change your email." })}
    ${role === "Staff" ? input("phone", "Phone", profile.phone, { full: true }) : ""}
    ${role === "Staff"
      ? `<div class="form-group form-group--full">
           <label class="label" for="bio">Bio</label>
           <textarea class="textarea" id="bio" placeholder="What can students come to you for?">${escapeHtml(profile.bio)}</textarea>
           <p class="hint">Students see this when booking appointments.</p>
         </div>`
      : ""}
    <div class="form-group form-group--full">
      <button type="submit" class="btn btn--primary" id="details-btn">
        <span class="btn__spinner"></span><span class="btn__text">Save changes</span>
      </button>
    </div>`;
}

$("details-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  const first = $("first-name");
  const last = $("last-name");

  let ok = true;
  for (const el of [first, last]) {
    const empty = !el.value.trim();
    el.classList.toggle("is-invalid", empty);
    el.closest(".form-group").querySelector(".field-msg").textContent = empty ? "Required" : "";
    if (empty) ok = false;
  }
  if (!ok) return;

  const values = { firstName: first.value.trim(), lastName: last.value.trim() };
  if (role === "Staff") Object.assign(values, { phone: $("phone").value.trim(), bio: $("bio").value.trim() });

  const btn = $("details-btn");
  btn.classList.add("is-loading");
  btn.disabled = true;
  try {
    const saved = await updateProfile(values);
    Object.assign(profile, values, saved ?? {});
    updateName(`${profile.firstName} ${profile.lastName}`);
    renderCard();
    // refresh the name in the navbar
    document.querySelector(".navbar")?.remove();
    renderNavbar();
    showToast("Profile saved");
  } catch (err) {
    showToast(err.message, "error");
  } finally {
    btn.classList.remove("is-loading");
    btn.disabled = false;
  }
});

// ---------- Change password ----------
$("password-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  const current = $("current-password");
  const next = $("new-password");
  const confirm = $("confirm-password");

  const errors = new Map();
  if (!current.value) errors.set(current, "Enter your current password");
  if (next.value.length < 6) errors.set(next, "At least 6 characters");
  else if (next.value === current.value) errors.set(next, "Must be different from the current one");
  if (confirm.value !== next.value) errors.set(confirm, "Passwords don't match");

  for (const el of [current, next, confirm]) {
    el.classList.toggle("is-invalid", errors.has(el));
    el.closest(".form-group").querySelector(".field-msg").textContent = errors.get(el) ?? "";
  }
  if (errors.size) return;

  const btn = $("password-btn");
  btn.classList.add("is-loading");
  btn.disabled = true;
  try {
    await changePassword({ currentPassword: current.value, newPassword: next.value });
    e.target.reset();
    showToast("Password updated");
  } catch (err) {
    showToast(err.message, "error");
  } finally {
    btn.classList.remove("is-loading");
    btn.disabled = false;
  }
});
