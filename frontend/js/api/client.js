import { API_BASE_URL } from "../config.js";
import { getToken, logout } from "../auth.js";

/**
 * The ONE function every request in the project goes through.
 *
 *   api("/meetings/my")
 *   api("/appointments", { method: "POST", body: { timeSlotId: 3 } })
 */
export async function api(path, { method = "GET", body } = {}) {
  const headers = { "Content-Type": "application/json" };
  const token = getToken();
  if (token) headers.Authorization = `Bearer ${token}`;

  let res;
  try {
    res = await fetch(API_BASE_URL + path, {
      method,
      headers,
      body: body ? JSON.stringify(body) : undefined,
    });
  } catch {
    // Backend not running, wrong port, certificate not trusted, or CORS blocked
    throw new Error(`Can't reach the server for ${method} ${path}. Is the backend running? (see HOW-TO-CONNECT.md)`);
  }

  if (res.status === 401) {
    logout(); // token missing, expired or refused → back to login
    throw new Error("Your session has ended. Please sign in again.");
  }

  if (res.status === 403) throw new Error("You don't have permission to do that.");
  if (!res.ok) throw await toError(res, method, path);

  if (res.status === 204) return null;

  const text = await res.text();
  return text ? JSON.parse(text) : null;
}

// Builds the Error a page shows
async function toError(res, method, path) {
  const text = await res.text();

  // A failed Result comes back as a list: [{ code, message }]
  let list = null;
  try {
    const json = JSON.parse(text);
    if (Array.isArray(json) && json.length) list = json;
  } catch {}

  let message;
  // Error.Failure("text") puts the text in code and "Failure Occurred" in message
  if (list) message = list.map((e) => (e.message === "Failure Occurred" && e.code ? e.code : e.message)).join(" ");
  else if (res.status === 404 || res.status === 405) message = `Not available yet: the backend has no ${method} ${path}.`;
  else if (res.status >= 500) message = "The server hit an error. Check the backend console.";
  else message = readError(text) || `Request failed (${res.status})`;

  // status and code let a js/api file react to a particular error
  return Object.assign(new Error(message), { status: res.status, code: list?.[0].code });
}

// ASP.NET returns errors as plain text or as { title, errors: { Field: ["msg"] } }
function readError(text) {
  try {
    const json = JSON.parse(text);
    if (json.errors) return Object.values(json.errors).flat().join(" ");
    return json.message || json.title || text;
  } catch {
    return text;
  }
}
