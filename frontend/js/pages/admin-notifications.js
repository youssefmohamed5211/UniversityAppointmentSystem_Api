import { requireRole } from "../auth.js";
import { renderNavbar } from "../components/navbar.js";
import { openFormModal } from "../components/form-modal.js";
import { showToast } from "../components/toast.js";
import { getAllDeliveries, sendNotification } from "../api/notifications.js";
import { getUsers } from "../api/users.js";
import { escapeHtml, formatDate, formatTime, skeleton, emptyState, errorState } from "../utils.js";

requireRole("Administrator");
renderNavbar();

const $ = (id) => document.getElementById(id);

$("list").innerHTML = skeleton(3);
load();

// The API returns one row per receiver: group them back into notifications
async function load() {
  try {
    const groups = new Map();
    for (const row of await getAllDeliveries()) {
      const g = groups.get(row.notificationId) ?? { ...row, total: 0, read: 0 };
      g.total++;
      if (row.isRead) g.read++;
      groups.set(row.notificationId, g);
    }
    render([...groups.values()].sort((a, b) => b.notificationId - a.notificationId));
  } catch (err) {
    $("list").innerHTML = errorState(err.message);
  }
}

function render(items) {
  $("list").innerHTML = items.length
    ? items
        .map(
          (n) => `
      <div class="list-item" style="align-items: flex-start" data-reveal>
        <div class="list-item__main">
          <div class="list-item__title">${escapeHtml(n.title)}</div>
          <p class="info-card__desc" style="margin-top: 4px">${escapeHtml(n.message)}</p>
          <div class="list-item__meta" style="margin-top: 6px">
            <span>👤 ${escapeHtml(n.senderName)}</span>
            <span>${formatDate(n.createdAt, { month: "short", day: "numeric" })} ${formatTime(n.createdAt)}</span>
            <span>Read by ${n.read} of ${n.total}</span>
          </div>
        </div>
      </div>`
        )
        .join("")
    : emptyState("🔔", "Nothing sent yet", "Notifications appear here once they are sent.");
  window.reveal($("list"));
}

$("send").addEventListener("click", () => {
  openFormModal({
    title: "New notification",
    submitText: "Send",
    values: { audience: "All" },
    fields: [
      { name: "title", label: "Title", required: true },
      { name: "message", label: "Message", type: "textarea", required: true },
      {
        name: "audience", label: "Send to", type: "select", required: true,
        options: [
          { value: "All", label: "All students and staff" },
          { value: "Student", label: "All students" },
          { value: "Staff", label: "All staff" },
        ],
      },
    ],
    onSubmit: async (v) => {
      try {
        const recipientIds = (await getUsers()).filter((u) => v.audience === "All" || u.role === v.audience).map((u) => u.id);
        await sendNotification({ title: v.title, message: v.message, recipientIds });
        showToast(`Sent to ${recipientIds.length} people`);
        load();
      } catch (err) {
        showToast(err.message, "error");
        return false;
      }
    },
  });
});
