// Light / dark mode. The choice is remembered in localStorage and applied to <html data-theme="...">.
const KEY = "theme";

export function getTheme() {
  return localStorage.getItem(KEY) === "dark" ? "dark" : "light";
}

export function applyTheme(theme = getTheme()) {
  document.documentElement.dataset.theme = theme;
}

export function toggleTheme() {
  const next = getTheme() === "dark" ? "light" : "dark";
  localStorage.setItem(KEY, next);
  applyTheme(next);
}

// Apply the saved choice as soon as any page imports this file
applyTheme();
