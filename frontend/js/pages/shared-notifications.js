import { requireRole } from "../auth.js";
import { renderNavbar, refreshUnreadDot } from "../components/navbar.js";
import { showToast } from "../components/toast.js";
import {
  getMyNotifications,
  markNotificationRead,
  markAllNotificationsRead
} from "../api/notifications.js";
import {
  escapeHtml,
  formatDate,
  formatTime,
  skeleton,
  emptyState,
  errorState,
  setupTabs
} from "../utils.js";

requireRole("Student", "Staff", "Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);

let notifications = [];
let currentTab = "all";

// Pick an icon from the title's wording
function iconFor(n) {
  const t = n.title.toLowerCase();

  if (t.includes("announcement")) return "📣";
  if (t.includes("feedback")) return "⭐";
  if (t.includes("approved")) return "✅";
  if (t.includes("cancel") || t.includes("declin") || t.includes("reject")) return "❌";
  if (t.includes("grade")) return "📊";
  if (t.includes("requirement") || t.includes("submission")) return "📝";
  if (t.includes("meeting")) return "👥";
  if (t.includes("appointment") || t.includes("book")) return "📅";

  return "🔔";
}

// "5 minutes ago", "Yesterday", "Nov 20"
function timeAgo(value) {
  const diff = (Date.now() - new Date(value)) / 1000;

  if (diff < 60) return "Just now";
  if (diff < 3600) return `${Math.floor(diff / 60)} min ago`;
  if (diff < 86400) return `${Math.floor(diff / 3600)} h ago`;
  if (diff < 172800) return `Yesterday at ${formatTime(value)}`;

  return formatDate(value, { month: "short", day: "numeric" });
}

// Initial loading
$("list").innerHTML = skeleton(4);

try {
  notifications = (await getMyNotifications()).sort(
    (a, b) => new Date(b.createdAt) - new Date(a.createdAt)
  );

  render();
} catch (err) {
  $("list").innerHTML = errorState(err.message);
}

setupTabs($("tabs"), (tab) => {
  currentTab = tab;
  render();
});

// Render notifications
function render() {
  const unread = notifications.filter((n) => !n.isRead);

  $("count-all").textContent = notifications.length;
  $("count-unread").textContent = unread.length;
  $("read-all").disabled = unread.length === 0;

  const list = currentTab === "unread" ? unread : notifications;

  $("list").innerHTML = list.length
    ? list
        .map(
          (n) => `
      <div class="notice ${n.isRead ? "" : "notice--unread"}" data-id="${n.id}" data-reveal>
        <div class="notice__icon">${iconFor(n)}</div>
        <div class="notice__main">
          <div class="notice__title">${escapeHtml(n.title)}</div>
          <div class="notice__text">${escapeHtml(n.message)}</div>
          <div class="notice__time">${timeAgo(n.createdAt)}</div>
        </div>
        ${n.isRead ? "" : `<span class="notice__dot" title="Unread"></span>`}
      </div>`
        )
        .join("")
    : currentTab === "unread"
    ? emptyState("🎉", "You're all caught up", "No unread notifications.")
    : emptyState(
        "🔔",
        "No notifications yet",
        "Updates about your appointments and meetings will appear here."
      );

  window.reveal($("list"));
}

// Click a notification → mark it as read
$("list").addEventListener("click", async (e) => {
  const item = e.target.closest(".notice");

  if (!item) return;

  const n = notifications.find(
    (x) => x.id === Number(item.dataset.id)
  );

  if (!n || n.isRead) return;

  // Update the interface immediately
  n.isRead = true;
  render();

  try {
    // Save the read status in the backend
    await markNotificationRead(n.id);

    // Update the navbar notification indicator
    await refreshUnreadDot();

  } catch (err) {
    // Restore the notification if the request fails
    n.isRead = false;
    render();

    await refreshUnreadDot();

    showToast(err.message, "error");
  }
});

// Mark all notifications as read
$("read-all").addEventListener("click", async () => {
  const unread = notifications.filter((n) => !n.isRead);

  if (unread.length === 0) return;

  // Update the interface immediately
  unread.forEach((n) => (n.isRead = true));
  render();

  try {
    // One request marks everything as read on the server
    await markAllNotificationsRead();

    // Update navbar notification indicator
    await refreshUnreadDot();

    showToast("All notifications marked as read");

  } catch (err) {
    // Reload the real data from the server
    try {
      notifications = (await getMyNotifications()).sort(
        (a, b) => new Date(b.createdAt) - new Date(a.createdAt)
      );
    } catch {
      // Restore the previous state if reloading also fails
      unread.forEach((n) => (n.isRead = false));
    }

    render();

    await refreshUnreadDot();

    showToast(err.message, "error");
  }
});
