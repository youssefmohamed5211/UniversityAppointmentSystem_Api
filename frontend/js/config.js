// =====================================================================
//  config.js: settings for connecting to the backend
//  Full instructions: HOW-TO-CONNECT.md
// =====================================================================

// Backend address
// (UniversityAppointmentSystem.Api/Properties/launchSettings.json → "https" → applicationUrl)
export const API_BASE_URL = "https://localhost:7189/api";

// Is POST /auth/login finished on the backend?
//   false = temporary sign-in: any email + password works, and the role is picked from the email
//   true  = real accounts only (the demo buttons disappear)
export const AUTH_READY = false;
