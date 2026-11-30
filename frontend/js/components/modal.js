// Popup dialog.
//
//   openModal({
//     title: "Cancel appointment?",
//     body: "<p>This can't be undone.</p>",      // HTML
//     confirmText: "Yes, cancel",
//     danger: true,
//     wide: true,                                 // wider popup for forms
//     onConfirm: async (modalEl) => { ... }      // return false to keep the modal open
//   });

import { escapeHtml } from "../utils.js";

export function openModal({
  title,
  body = "",
  confirmText = "Confirm",
  cancelText = "Cancel",
  danger = false,
  wide = false,
  onConfirm,
}) {
  const backdrop = document.createElement("div");
  backdrop.className = "modal-backdrop";
  backdrop.innerHTML = `
    <div class="modal ${wide ? "modal--wide" : ""}" role="dialog" aria-modal="true" aria-labelledby="modal-title">
      <h3 class="modal__title" id="modal-title">${escapeHtml(title)}</h3>
      <div class="modal__body">${body}</div>
      <div class="modal__actions">
        <button type="button" class="btn btn--secondary" data-close>${escapeHtml(cancelText)}</button>
        <button type="button" class="btn ${danger ? "btn--danger" : "btn--primary"}" data-confirm>
          <span class="btn__spinner"></span>
          <span class="btn__text">${escapeHtml(confirmText)}</span>
        </button>
      </div>
    </div>`;

  document.body.appendChild(backdrop);
  document.body.style.overflow = "hidden";

  const modal = backdrop.querySelector(".modal");
  const confirmBtn = backdrop.querySelector("[data-confirm]");
  let closed = false;

  function close() {
    if (closed) return;
    closed = true;
    document.removeEventListener("keydown", onKey);
    document.body.style.overflow = "";
    backdrop.classList.add("is-leaving");
    backdrop.addEventListener("animationend", () => backdrop.remove(), { once: true });
  }

  function onKey(e) {
    if (e.key === "Escape") close();
  }

  document.addEventListener("keydown", onKey);

  backdrop.addEventListener("click", (e) => {
    if (e.target === backdrop || e.target.closest("[data-close]")) close();
  });

  confirmBtn.addEventListener("click", async () => {
    if (!onConfirm) return close();

    confirmBtn.classList.add("is-loading");
    confirmBtn.disabled = true;
    try {
      const result = await onConfirm(modal);
      if (result !== false) close();
    } finally {
      confirmBtn.classList.remove("is-loading");
      confirmBtn.disabled = false;
    }
  });

  // Focus the first input, or the confirm button
  setTimeout(() => (modal.querySelector("input, textarea, select") || confirmBtn).focus(), 60);

  return { close, element: modal };
}
