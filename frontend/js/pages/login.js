// Login page logic: validation, calling the backend, saving the login, redirecting.

import { api, isMocked } from "../api/client.js";
import { saveLogin, isLoggedIn, getRole, homePageFor } from "../auth.js";
import { showToast } from "../components/toast.js";

// Already logged in? Go straight to your dashboard.
if (isLoggedIn()) {
  window.location.href = homePageFor(getRole());
}

const form = document.querySelector("#login-form");
const card = document.querySelector(".auth__card");
const button = document.querySelector("#login-btn");
const alertBox = document.querySelector("#login-alert");
const alertText = document.querySelector("#login-alert-text");

const emailField = document.querySelector("#email");
const passwordField = document.querySelector("#password");

// ---------- Show / hide password ----------
document.querySelector("#toggle-password").addEventListener("click", (e) => {
  const showing = passwordField.type === "text";
  passwordField.type = showing ? "password" : "text";
  e.currentTarget.setAttribute("aria-label", showing ? "Show password" : "Hide password");
  e.currentTarget.textContent = showing ? "👁" : "🙈";
});

// Is login still fake? (see USE_MOCK / REAL_ENDPOINTS in config.js)
const FAKE_LOGIN = isMocked("/auth/login");

// ---------- Demo role buttons (only shown while login is fake) ----------
if (!FAKE_LOGIN) {
  document.querySelectorAll("[data-demo], .divider").forEach((el) => el.remove());
  document.querySelector(".roles")?.remove();
}

document.querySelectorAll("[data-demo]").forEach((chip) => {
  chip.addEventListener("click", () => {
    emailField.value = chip.dataset.demo;
    passwordField.value = "password123";
    clearErrors();
    form.requestSubmit();
  });
});

// ---------- Validation helpers ----------
function setError(input, message) {
  const field = input.closest(".field");
  field.classList.add("field--error");
  field.querySelector(".field__error").textContent = message;
}

function clearErrors() {
  document.querySelectorAll(".field").forEach((f) => {
    f.classList.remove("field--error");
    f.querySelector(".field__error").textContent = "";
  });
  alertBox.classList.remove("is-shown");
}

function validate() {
  let ok = true;
  const email = emailField.value.trim();
  const password = passwordField.value;

  if (!email) {
    setError(emailField, "Email is required");
    ok = false;
  } else if (!/^\S+@\S+\.\S+$/.test(email)) {
    setError(emailField, "Enter a valid email address");
    ok = false;
  }

  if (!password) {
    setError(passwordField, "Password is required");
    ok = false;
  } else if (password.length < 6) {
    setError(passwordField, "Password must be at least 6 characters");
    ok = false;
  }

  return ok;
}

function shakeCard() {
  card.classList.remove("shake");
  void card.offsetWidth; // restart the animation
  card.classList.add("shake");
}

// ---------- Fake login while the backend isn't ready ----------
function mockLogin(email) {
  const role = email.includes("admin")
    ? "Administrator"
    : email.includes("staff") || email.startsWith("dr")
    ? "Staff"
    : "Student";

  // The demo accounts get the names used in js/mock/data.js
  const demoNames = { "student@uni.edu": "Karim Mohamed", "staff@uni.edu": "Dr. Sara Ali", "admin@uni.edu": "Admin Office" };
  const name = demoNames[email] ?? email.split("@")[0];

  return new Promise((resolve) =>
    setTimeout(() => resolve({ token: "mock-token", role, name }), 900)
  );
}

// ---------- Submit ----------
form.addEventListener("submit", async (e) => {
  e.preventDefault();
  clearErrors();

  if (!validate()) {
    shakeCard();
    return;
  }

  button.classList.add("is-loading");
  button.disabled = true;

  try {
    const email = emailField.value.trim();
    const password = passwordField.value;

    const data = FAKE_LOGIN
      ? await mockLogin(email)
      : await api("/auth/login", { method: "POST", body: { email, password } });

    saveLogin(data);
    showToast(`Welcome back, ${data.name}!`);

    setTimeout(() => {
      window.location.href = homePageFor(data.role);
    }, 700);
  } catch (err) {
    alertText.textContent = err.message || "Wrong email or password";
    alertBox.classList.add("is-shown");
    shakeCard();
    button.classList.remove("is-loading");
    button.disabled = false;
  }
});

// Remove a field's error as soon as the user starts typing again
[emailField, passwordField].forEach((input) =>
  input.addEventListener("input", () => {
    const field = input.closest(".field");
    field.classList.remove("field--error");
    field.querySelector(".field__error").textContent = "";
  })
);
