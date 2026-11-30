import { API_BASE_URL, USE_MOCK, REAL_ENDPOINTS } from "../config.js";
import { getToken, getRole, logout } from "../auth.js";
import { MOCK } from "../mock/data.js";

/**
 * The ONE function every request in the project goes through.
 *
 *   api("/meetings/my")
 *   api("/appointments", { method: "POST", body: { timeSlotId: 3 } })
 *
 * It decides per endpoint whether to use the fake data or the real backend
 * (see USE_MOCK and REAL_ENDPOINTS in config.js).
 */
export async function api(path, { method = "GET", body } = {}) {
  return isMocked(path) ? mockRequest(path, method, body) : realRequest(path, method, body);
}

/** true when this path is answered by js/mock/data.js instead of the backend */
export function isMocked(path) {
  if (!USE_MOCK) return false;
  const clean = path.split("?")[0];
  return !REAL_ENDPOINTS.some((p) => clean === p || clean.startsWith(p + "/"));
}

// =====================================================================
//  Real backend
// =====================================================================
async function realRequest(path, method, body) {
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
    throw new Error(`Can't reach the server for ${method} ${path}. Is the backend running? (see HOW-TO-CONNECT.md)`);
  }

  if (res.status === 401) {
    // Logged in with the fake login while this endpoint is real:
    // the backend can't accept the fake token, so explain instead of logging out.
    if (token === "mock-token") {
      throw new Error(
        `The backend rejected ${path} (401). You're using the fake login: ` +
          `remove [Authorize] from that controller while testing, or add "/auth" to REAL_ENDPOINTS.`
      );
    }
    logout(); // real token expired → back to login
    return;
  }

  if (res.status === 403) throw new Error("You don't have permission to do that.");
  if (res.status === 404) throw new Error(`Not found: ${method} ${path}. Check the URL in the js/api file.`);

  if (!res.ok) {
    const text = await res.text();
    throw new Error(readError(text) || `Request failed (${res.status})`);
  }

  if (res.status === 204) return null;

  const text = await res.text();
  return text ? JSON.parse(text) : null;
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

// =====================================================================
//  Fake backend (js/mock/data.js)
//  Changes you make (add/edit/delete) are kept until you close the tab.
// =====================================================================
const STORAGE_KEY = "mockdb";
const MOCK_VERSION = JSON.stringify(MOCK).length; // data.js changed → start fresh

let db = loadDb();

function loadDb() {
  try {
    const saved = JSON.parse(sessionStorage.getItem(STORAGE_KEY));
    if (saved?.version === MOCK_VERSION) return saved.data;
  } catch {}
  return structuredClone(MOCK);
}

function saveDb() {
  try {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify({ version: MOCK_VERSION, data: db }));
  } catch {}
}

/** Throw away fake changes and reload data.js (run resetMockData() in the browser console) */
export function resetMockData() {
  sessionStorage.removeItem(STORAGE_KEY);
  db = structuredClone(MOCK);
}
window.resetMockData = resetMockData;

// Endpoints that change something without being a plain add/edit/delete.
// Each one updates the fake data so the change survives a page reload.
function patch(keys, id, changes) {
  for (const key of keys) db[key]?.filter((x) => x.id === id).forEach((x) => Object.assign(x, changes));
}
const MOCK_ACTIONS = [
  [/^\/notifications\/read-all$/, () => db["/notifications/my"]?.forEach((n) => (n.isRead = true))],
  [/^\/notifications\/(\d+)\/read$/, (id) => patch(["/notifications/my"], id, { isRead: true })],
  [/^\/appointments\/(\d+)\/approve$/, (id) => patch(["/appointments/staff", "/appointments/my"], id, { status: "Approved" })],
  [/^\/appointments\/(\d+)\/cancel$/, (id) => patch(["/appointments/staff", "/appointments/my"], id, { status: "Cancelled" })],
  [/^\/meetings\/(\d+)\/cancel$/, (id) => patch(["/meetings/staff", "/meetings/my"], id, { status: "Cancelled" })],
  [/^\/submissions\/(\d+)\/grade$/, (id, body) => patch(["/submissions/staff"], id, body)],
];

const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const copy = (v) => (v === undefined ? v : structuredClone(v));

async function mockRequest(path, method, body) {
  await wait(method === "GET" ? 250 : 500);

  const clean = path.split("?")[0];

  // /profile: the fake data keeps one profile per role (see data.js)
  if (clean === "/profile") {
    const role = getRole();
    if (method === "PUT") {
      db["/profile"][role] = { ...db["/profile"][role], ...body };
      saveDb();
    }
    return copy(db["/profile"][role]);
  }
  if (clean.startsWith("/profile/")) return null; // e.g. PUT /profile/password

  const byId = clean.match(/^(.*)\/(\d+)$/); // "/departments/3" → ["/departments", 3]
  const collection = byId ? db[byId[1]] : null;
  const id = byId ? Number(byId[2]) : null;

  // ---------- GET ----------
  if (method === "GET") {
    if (clean in db) return copy(db[clean]);
    if (Array.isArray(collection)) {
      const item = collection.find((x) => x.id === id);
      if (item) return copy(item);
    }
    throw new Error(`No fake data for GET ${clean}. Add "${clean}" to js/mock/data.js`);
  }

  // ---------- Actions like PUT /appointments/5/approve ----------
  for (const [pattern, apply] of MOCK_ACTIONS) {
    const match = clean.match(pattern);
    if (match && method !== "GET") {
      apply(Number(match[1]), body);
      saveDb();
      return null;
    }
  }

  // ---------- POST to a list → add ----------
  if (method === "POST" && Array.isArray(db[clean])) {
    const item = { createdAt: new Date().toISOString().slice(0, 19), ...body, id: Math.max(0, ...db[clean].map((x) => x.id)) + 1 };
    db[clean].push(item);
    saveDb();
    return copy(item);
  }

  // ---------- PUT /list/5 → update ----------
  if (method === "PUT" && Array.isArray(collection)) {
    const i = collection.findIndex((x) => x.id === id);
    if (i >= 0) {
      collection[i] = { ...collection[i], ...body, id };
      saveDb();
      return copy(collection[i]);
    }
  }

  // ---------- PUT to a single object (e.g. /profile) → update ----------
  if (method === "PUT" && db[clean] && !Array.isArray(db[clean])) {
    db[clean] = { ...db[clean], ...body };
    saveDb();
    return copy(db[clean]);
  }

  // ---------- DELETE /list/5 → remove ----------
  if (method === "DELETE" && Array.isArray(collection)) {
    byId && (db[byId[1]] = collection.filter((x) => x.id !== id));
    saveDb();
    return null;
  }

  // Anything else (e.g. PUT /appointments/5/cancel): pretend it worked
  return { id: Date.now(), ...(body ?? {}) };
}
