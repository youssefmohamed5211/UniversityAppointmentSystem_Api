import { requireRole, getRole, updateName } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { showToast } from "../components/toast.js";
import { getProfile, updateMyStaffProfile } from "../api/profile.js";
import { escapeHtml, initials, avatarColor, shortDate, errorState } from "../utils.js";

requireRole("Student", "Staff", "Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);
const role = getRole();
const ROLE_LABELS = { Student: "Student", Staff: "Staff member", Administrator: "Administrator" };
const POSITION_LABELS = { Doctor: "Doctor", TA: "Teaching Assistant" };

let profile;

try {
  profile = await getProfile(role);
  const name = `${profile.firstName} ${profile.lastName}`.trim();
  if (name) {
    updateName(name); // the navbar shows the real name from now on
    document.querySelector(".navbar")?.remove();
    renderNavbar();
  }
  renderCard();
  renderDetailsForm();
} catch (err) {
  $("profile-card").innerHTML = errorState(err.message);
  $("details-form").innerHTML = "";
}

// The backend has no route for changing passwords yet
$("password-form").innerHTML = `<p class="hint">Changing your password isn't available yet. Ask an administrator for help.</p>`;

// ---------- Left card ----------
function renderCard() {
  const name = `${profile.firstName} ${profile.lastName}`.trim() || profile.email;
  const facts = [];

  if (role === "Student") {
    if (profile.createdAt) facts.push(["Member since", shortDate(profile.createdAt)]);
    facts.push(["Academic level", profile.academicLevel || "-"]);
    facts.push(["GPA", profile.gpa != null ? Number(profile.gpa).toFixed(2) : "-"]);
    facts.push(["Nationality", profile.nationality || "-"]);
    if (profile.dateOfBirth) facts.push(["Date of birth", shortDate(profile.dateOfBirth)]);
  }
  if (role === "Staff") {
    facts.push(["Position", POSITION_LABELS[profile.position] ?? (profile.position || "-")]);
    facts.push(["Office", profile.officeNumber || "-"]);
    facts.push(["Department", profile.departmentName || "-"]);
    if (profile.hiredDate) facts.push(["Hired", shortDate(profile.hiredDate)]);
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
// Names and email can only be changed by an administrator; staff can edit their phone and bio.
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
  const staff = role === "Staff";
  $("details-form").innerHTML = `
    ${input("first-name", "First name", profile.firstName, { readonly: true })}
    ${input("last-name", "Last name", profile.lastName, { readonly: true })}
    ${input("email", "Email", profile.email, { full: true, readonly: true, hint: "Ask an administrator to change your name or email." })}
    ${staff ? input("phone", "Phone", profile.phone, { full: true }) : ""}
    ${staff
      ? `<div class="form-group form-group--full">
           <label class="label" for="bio">Bio</label>
           <textarea class="textarea" id="bio" placeholder="What can students come to you for?">${escapeHtml(profile.bio)}</textarea>
           <p class="hint">Students see this when booking appointments.</p>
         </div>
         <div class="form-group form-group--full">
           <button type="submit" class="btn btn--primary" id="details-btn">
             <span class="btn__spinner"></span><span class="btn__text">Save changes</span>
           </button>
         </div>`
      : ""}`;
}

$("details-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  if (role !== "Staff") return;

  const phone = $("phone");
  const empty = !phone.value.trim();
  phone.classList.toggle("is-invalid", empty);
  phone.closest(".form-group").querySelector(".field-msg").textContent = empty ? "Required" : "";
  if (empty) return;

  const values = { phone: phone.value.trim(), bio: $("bio").value.trim() };
  const btn = $("details-btn");
  btn.classList.add("is-loading");
  btn.disabled = true;
  try {
    await updateMyStaffProfile(values);
    Object.assign(profile, values);
    showToast("Profile saved");
  } catch (err) {
    showToast(err.message, "error");
  } finally {
    btn.classList.remove("is-loading");
    btn.disabled = false;
  }
});
