import { api } from "./client.js";

// backend role name → the name the pages use
const ROLES = { Admin: "Administrator", Staff: "Staff", Student: "Student" };

// backend → page: { userId, email, userName, role: ["Admin"], token } → { token, role, name }
export const toLogin = (u) => {
  const backendRole = Object.keys(ROLES).find((r) => u.role?.includes(r));
  if (!backendRole) throw new Error("This account has no role. Ask the administrator.");
  return { token: u.token, role: ROLES[backendRole], name: u.userName.split("@")[0] };
};

export async function login(email, password) {
  try {
    return toLogin(await api("/authentication/login", { method: "POST", body: { email, password } }));
  } catch (err) {
    // A refused login arrives as { code: "<the readable reason>", message: "Failure Occurred" }
    if (err.status === 400 && err.code) throw new Error(err.code);
    throw err;
  }
}
