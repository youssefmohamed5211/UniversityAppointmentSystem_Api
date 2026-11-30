// Everything about "who is logged in".
// Login info is stored in the browser's localStorage after a successful login.

export function saveLogin({ token, role, name }) {
  localStorage.setItem("token", token);
  localStorage.setItem("role", role);
  localStorage.setItem("name", name);
}

export const getToken = () => localStorage.getItem("token");
export const getRole  = () => localStorage.getItem("role");
export const getName  = () => localStorage.getItem("name");

export const isLoggedIn = () => !!getToken();

// After the user edits their name on the profile page
export const updateName = (name) => localStorage.setItem("name", name);

export function logout() {
  localStorage.removeItem("token");
  localStorage.removeItem("role");
  localStorage.removeItem("name");
  window.location.href = "/index.html";
}

/**
 * Put at the top of every protected page.
 *   requireRole("Student")
 *   requireRole("Staff", "Administrator")   // more than one role allowed
 */
export function requireRole(...roles) {
  if (!isLoggedIn() || !roles.includes(getRole())) {
    window.location.href = "/index.html";
  }
}

// Where each role goes right after login
export function homePageFor(role) {
  const pages = {
    Student: "/pages/student/dashboard.html",
    Staff: "/pages/staff/dashboard.html",
    Administrator: "/pages/admin/dashboard.html",
  };
  return pages[role] ?? "/index.html";
}