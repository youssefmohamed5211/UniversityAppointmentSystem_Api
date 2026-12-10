// A full "manage a list" page section: search, tabs, table, add / edit / delete.
// Used by the admin pages (departments, courses, offices, users, announcements).
//
//   createCrudPage({
//     root: document.getElementById("crud"),
//     singular: "department",
//     load: getDepartments,                       // async () => items
//     create: createDepartment,                   // async (values) => newItem
//     update: updateDepartment,                   // async (id, values) => updatedItem
//     remove: deleteDepartment,                   // async (id) => void
//     columns: [{ label: "Name", render: (item) => "html" }],
//     fields: (item) => [ ...form fields, see form-modal.js ],   // item is null when adding
//     searchText: (item) => "text to search in",
//     tabs: [{ key: "all", label: "All", filter: () => true }],  // optional
//     defaults: () => ({ isActive: true }),                      // optional
//     action: { label: (item) => "text", run: async (item) => "message" },  // optional row button
//   });

import { openModal } from "./modal.js";
import { openFormModal } from "./form-modal.js";
import { showToast } from "./toast.js";
import { escapeHtml, emptyState, errorState } from "../utils.js";

const ICON_EDIT = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 20h9"/><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4Z"/></svg>`;
const ICON_DELETE = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 6h18"/><path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6"/><path d="M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/></svg>`;
const ICON_SEARCH = `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round"><circle cx="11" cy="11" r="7"/><path d="m21 21-4.3-4.3"/></svg>`;

export async function createCrudPage(opts) {
  const {
    root,
    singular,
    load,
    create,
    update,
    remove,
    columns,
    fields,
    searchText = () => "",
    searchPlaceholder = `Search ${singular}s…`,
    tabs = null,
    emptyIcon = "📂",
    deleteText = (item) => `This ${singular} will be permanently deleted.`,
    toFormValues = (item) => item, // may be async (e.g. load full details from the API)
    defaults = () => ({}), // starting values when adding
    onChange = () => {},
    action = null, // extra button on every row
  } = opts;

  let items = [];
  let currentTab = tabs?.[0]?.key;

  root.innerHTML = `
    <div class="toolbar" data-reveal>
      ${tabs
        ? `<div class="tabs" data-tabs>
             ${tabs.map((t, i) => `<button class="tab ${i === 0 ? "is-active" : ""}" data-tab="${t.key}">${escapeHtml(t.label)}<span class="tab__count" data-count="${t.key}"></span></button>`).join("")}
           </div>`
        : ""}
      <div class="search">
        ${ICON_SEARCH}
        <input type="search" data-search placeholder="${escapeHtml(searchPlaceholder)}" />
      </div>
      ${create ? `<button class="btn btn--primary" data-add>+ Add ${escapeHtml(singular)}</button>` : ""}
    </div>

    <div class="table-card" data-reveal>
      <table class="table">
        <thead>
          <tr>
            ${columns.map((c) => `<th>${escapeHtml(c.label)}</th>`).join("")}
            ${update || remove || action ? `<th class="table__actions-col"><span class="sr-only">Actions</span></th>` : ""}
          </tr>
        </thead>
        <tbody data-body>
          ${Array.from({ length: 4 }, () => `<tr><td colspan="${columns.length + 1}"><div class="skeleton" style="height: 28px"></div></td></tr>`).join("")}
        </tbody>
      </table>
      <div data-empty></div>
    </div>`;

  const $ = (sel) => root.querySelector(sel);

  // ---------- Rendering ----------
  function render() {
    if (tabs) {
      tabs.forEach((t) => ($(`[data-count="${t.key}"]`).textContent = items.filter(t.filter).length));
    }

    const text = $("[data-search]").value.trim().toLowerCase();
    const tab = tabs?.find((t) => t.key === currentTab);
    const visible = items
      .filter((item) => !tab || tab.filter(item))
      .filter((item) => !text || searchText(item).toLowerCase().includes(text));

    $("[data-body]").innerHTML = visible
      .map(
        (item) => `
        <tr data-id="${item.id}">
          ${columns.map((c) => `<td data-label="${escapeHtml(c.label)}">${c.render(item)}</td>`).join("")}
          ${update || remove || action
            ? `<td class="table__actions">
                 ${action ? `<button class="btn btn--secondary btn--sm" data-action="${item.id}">${escapeHtml(action.label(item))}</button>` : ""}
                 ${update ? `<button class="icon-btn" data-edit="${item.id}" title="Edit" aria-label="Edit">${ICON_EDIT}</button>` : ""}
                 ${remove ? `<button class="icon-btn icon-btn--danger" data-delete="${item.id}" title="Delete" aria-label="Delete">${ICON_DELETE}</button>` : ""}
               </td>`
            : ""}
        </tr>`
      )
      .join("");

    $("[data-empty]").innerHTML = visible.length
      ? ""
      : text
      ? emptyState("🔍", "No matches", `Nothing matches "${text}".`)
      : emptyState(emptyIcon, `No ${singular}s yet`, create ? `Click "+ Add ${singular}" to create the first one.` : "Nothing here yet.");

    window.reveal(root);
  }

  // ---------- Loading ----------
  async function reload() {
    try {
      items = await load();
      render();
      onChange(items);
    } catch (err) {
      $("[data-body]").innerHTML = "";
      $("[data-empty]").innerHTML = errorState(err.message);
    }
  }

  // ---------- Events ----------
  $("[data-search]").addEventListener("input", render);

  if (tabs) {
    $("[data-tabs]").addEventListener("click", (e) => {
      const btn = e.target.closest(".tab");
      if (!btn) return;
      root.querySelectorAll(".tab").forEach((t) => t.classList.toggle("is-active", t === btn));
      currentTab = btn.dataset.tab;
      render();
    });
  }

  $("[data-add]")?.addEventListener("click", () => openEditor(null));

  root.addEventListener("click", (e) => {
    const edit = e.target.closest("[data-edit]");
    const del = e.target.closest("[data-delete]");
    const extra = e.target.closest("[data-action]");
    if (extra) runAction(extra, items.find((x) => x.id === Number(extra.dataset.action)));
    if (edit) openEditor(items.find((x) => x.id === Number(edit.dataset.edit))).catch((err) => showToast(err.message, "error"));
    if (del) confirmDelete(items.find((x) => x.id === Number(del.dataset.delete)));
  });

  async function runAction(button, item) {
    button.disabled = true;
    try {
      showToast(await action.run(item));
      render();
      onChange(items);
    } catch (err) {
      showToast(err.message, "error");
      button.disabled = false;
    }
  }

  async function openEditor(item) {
    const values = item ? await toFormValues(item) : defaults();
    await openFormModal({
      title: item ? `Edit ${singular}` : `Add ${singular}`,
      submitText: item ? "Save changes" : `Add ${singular}`,
      fields: fields(item),
      values,
      onSubmit: async (values) => {
        try {
          if (item) {
            const saved = await update(item.id, values);
            Object.assign(item, values, saved ?? {}, { id: item.id });
            showToast(`${capitalize(singular)} updated`);
          } else {
            const saved = await create(values);
            items.unshift({ ...values, ...(saved ?? {}) });
            showToast(`${capitalize(singular)} added`);
          }
          render();
          onChange(items);
        } catch (err) {
          showToast(err.message, "error");
          return false;
        }
      },
    });
  }

  function confirmDelete(item) {
    openModal({
      title: `Delete this ${singular}?`,
      body: `<p>${deleteText(item)}</p>`,
      confirmText: "Delete",
      danger: true,
      onConfirm: async () => {
        try {
          await remove(item.id);
          items = items.filter((x) => x.id !== item.id);
          render();
          onChange(items);
          showToast(`${capitalize(singular)} deleted`);
        } catch (err) {
          showToast(err.message, "error");
          return false;
        }
      },
    });
  }

  await reload();
  return { reload, getItems: () => items };
}

const capitalize = (s) => s.charAt(0).toUpperCase() + s.slice(1);
