// =====================================================================
//  config.js: the ONLY file you edit to switch between fake and real data
//  Full instructions: HOW-TO-CONNECT.md
// =====================================================================

// Backend address: ask your teammate for the exact port
// (UniversityAppointmentSystem.Api/Properties/launchSettings.json → "https" → applicationUrl)
export const API_BASE_URL = "https://localhost:7001/api";

// Master switch
//   true  = endpoints use the fake data in js/mock/data.js,
//           EXCEPT the ones listed in REAL_ENDPOINTS below
//   false = every endpoint uses the real backend (mock data is ignored)
export const USE_MOCK = true;

// Endpoints that are finished on the backend.
// While USE_MOCK is true, anything starting with one of these goes to the real backend.
//   "/departments"  →  covers /departments, /departments/5, ...
//   "/auth"         →  real login (also hides the demo buttons on the login page)
// Remove an entry to go back to fake data for that endpoint.
export const REAL_ENDPOINTS = [
  // "/auth",
  // "/departments",
  // "/offices",
];
