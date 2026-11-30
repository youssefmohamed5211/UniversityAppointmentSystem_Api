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
    // Signed in with the temporary login: the backend can't accept that token,
    // so explain instead of logging out.
    if (token === "temp-token") {
      throw new Error(`The backend rejected ${path} (401). It needs a real login, which isn't connected yet.`);
    }
    logout(); // real token expired → back to login
    return;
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
  if (list) message = list.map((e) => e.message).join(" ");
  else if (res.status === 404 || res.status === 405) message = `Not available yet: the backend has no ${method} ${path}.`;
  else if (res.status >= 500) message = "The server hit an error. Check the backend console.";
  else message = readError(text) || `Request failed (${res.status})`;

  return new Error(message);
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
