import { API_BASE_URL, USE_MOCK } from "../config.js";
import { getToken, logout } from "../auth.js";

/**
 * The ONE function every request in the project goes through.
 *
 * Examples:
 *   api("/meetings/my")
 *   api("/appointments", { method: "POST", body: { timeSlotId: 3 } })
 */
export async function api(path, { method = "GET", body } = {}) {
  // ---------- Mock mode ----------
  if (USE_MOCK) {
    // GET: read a fake JSON file.  "/meetings/my?x=1"  ->  "meetings_my.json"
    if (method === "GET") {
      const fileName = path.split("?")[0].replace(/^\//, "").replaceAll("/", "_");
      const res = await fetch(`/js/mock/${fileName}.json`);

      if (!res.ok) {
        throw new Error(`Mock file not found: js/mock/${fileName}.json`);
      }
      return res.json();
    }

    // POST / PUT / DELETE: pretend it worked after a short delay
    await new Promise((resolve) => setTimeout(resolve, 600));
    return { id: Date.now(), ...(body ?? {}) };
  }

  // ---------- Real backend ----------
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
    // Backend not running, wrong port, or CORS blocked
    throw new Error("Can't reach the server. Is the backend running?");
  }

  // Token expired or invalid -> back to login
  if (res.status === 401) {
    logout();
    return;
  }

  if (!res.ok) {
    const message = await res.text();
    throw new Error(message || `Request failed (${res.status})`);
  }

  // 204 No Content (e.g. after DELETE) has no body
  if (res.status === 204) return null;

  return res.json();
}