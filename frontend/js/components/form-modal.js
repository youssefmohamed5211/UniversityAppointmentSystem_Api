// A popup with a form, built from a list of fields.
//
//   openFormModal({
//     title: "Add department",
//     fields: [
//       { name: "name", label: "Name", required: true },
//       { name: "code", label: "Code", required: true, half: true },
//       { name: "departmentId", label: "Department", type: "select", numeric: true,
//         options: async () => [{ value: 1, label: "CS" }] },
//       { name: "isActive", label: "Active", type: "checkbox" },
//     ],
//     values: { name: "CS" },                 // starting values (when editing)
//     onSubmit: async (values) => { ... },    // return false to keep the popup open
//   });
//
// Field types: text, email, password, url, number, textarea, select, checkbox,
//              date, time, datetime-local, checklist (pick several from a list)
// Extra options per field:
//   required, placeholder, hint, min, max, half (two per row),
//   numeric (select/checklist values become numbers),
//   showIf: (values) => boolean   (hide the field unless true)
//   validate: (value, values) => "error message" or ""

import { openModal } from "./modal.js";
import { escapeHtml } from "../utils.js";

export async function openFormModal({
  title,
  fields,
  values = {},
  submitText = "Save",
  intro = "",
  onSubmit,
}) {
  // Load dropdown options first (they may come from the API)
  const resolved = await Promise.all(
    fields.map(async (f) => ({
      ...f,
      options: typeof f.options === "function" ? await f.options() : f.options ?? [],
    }))
  );

  const { element } = openModal({
    title,
    wide: true,
    confirmText: submitText,
    body: `
      ${intro}
      <form class="form-grid" novalidate>
        ${resolved.map((f) => fieldHtml(f, values[f.name])).join("")}
        <button type="submit" hidden></button>
      </form>`,
    onConfirm: async (modal) => {
      const form = modal.querySelector("form");
      const data = collect(form, resolved);
      if (!validate(form, resolved, data)) return false;
      return onSubmit(data);
    },
  });

  const form = element.querySelector("form");

  // Pressing Enter submits
  form.addEventListener("submit", (e) => {
    e.preventDefault();
    element.closest(".modal-backdrop").querySelector("[data-confirm]").click();
  });

  // Show/hide fields that depend on other fields (e.g. role-specific fields)
  const refresh = () => {
    const data = collect(form, resolved);
    resolved.forEach((f) => {
      if (!f.showIf) return;
      form.querySelector(`[data-field="${f.name}"]`).hidden = !f.showIf(data);
    });
  };
  form.addEventListener("input", refresh);
  form.addEventListener("change", refresh);
  refresh();

  // Clear a field's error as soon as it's edited
  form.addEventListener("input", (e) => {
    const group = e.target.closest("[data-field]");
    if (group) clearError(group);
  });
}

// ---------------------------------------------------------------------
function fieldHtml(f, value) {
  const id = `f-${f.name}`;
  const v = value ?? (f.type === "checkbox" ? false : "");
  const req = f.required ? ` <span class="req">*</span>` : "";
  const cls = `form-group ${f.half ? "" : "form-group--full"}`;
  const ph = f.placeholder ? `placeholder="${escapeHtml(f.placeholder)}"` : "";
  const hint = f.hint ? `<p class="hint">${escapeHtml(f.hint)}</p>` : "";
  const msg = `<small class="field-msg"></small>`;

  let control;
  switch (f.type) {
    case "textarea":
      control = `<textarea class="textarea" id="${id}" name="${f.name}" ${ph}>${escapeHtml(v)}</textarea>`;
      break;

    case "select":
      control = `
        <select class="input" id="${id}" name="${f.name}">
          <option value="">${escapeHtml(f.placeholder ?? "Choose…")}</option>
          ${f.options
            .map((o) => `<option value="${escapeHtml(o.value)}" ${String(o.value) === String(v) ? "selected" : ""}>${escapeHtml(o.label)}</option>`)
            .join("")}
        </select>`;
      break;

    case "checkbox":
      return `
        <div class="${cls}" data-field="${f.name}">
          <label class="switch">
            <input type="checkbox" id="${id}" name="${f.name}" ${v ? "checked" : ""} />
            <span class="switch__track"></span>
            <span>${escapeHtml(f.label)}</span>
          </label>
          ${hint}${msg}
        </div>`;

    case "checklist": {
      const selected = new Set((v || []).map(String));
      control = `
        <div class="checklist" id="${id}">
          ${f.options.length
            ? f.options
                .map(
                  (o) => `
              <label class="checklist__item">
                <input type="checkbox" name="${f.name}" value="${escapeHtml(o.value)}" ${selected.has(String(o.value)) ? "checked" : ""} />
                <span>${escapeHtml(o.label)}</span>
                ${o.sub ? `<small>${escapeHtml(o.sub)}</small>` : ""}
              </label>`
                )
                .join("")
            : `<p class="hint">Nothing to choose from yet.</p>`}
        </div>`;
      break;
    }

    default: {
      const type = f.type ?? "text";
      const min = f.min != null ? `min="${f.min}"` : "";
      const max = f.max != null ? `max="${f.max}"` : "";
      const step = f.step != null ? `step="${f.step}"` : "";
      control = `<input class="input" id="${id}" name="${f.name}" type="${type}" value="${escapeHtml(v)}" ${ph} ${min} ${max} ${step} />`;
    }
  }

  return `
    <div class="${cls}" data-field="${f.name}">
      <label class="label" for="${id}">${escapeHtml(f.label)}${req}</label>
      ${control}
      ${hint}${msg}
    </div>`;
}

function collect(form, fields) {
  const data = {};
  for (const f of fields) {
    if (f.type === "checklist") {
      const checked = [...form.querySelectorAll(`input[name="${f.name}"]:checked`)].map((i) => i.value);
      data[f.name] = f.numeric ? checked.map(Number) : checked;
      continue;
    }

    const el = form.elements[f.name];
    if (!el) continue;

    if (f.type === "checkbox") {
      data[f.name] = el.checked;
    } else if (f.type === "number" || f.numeric) {
      data[f.name] = el.value === "" ? null : Number(el.value);
    } else {
      const text = el.value.trim();
      data[f.name] = text === "" ? null : text;
    }
  }
  return data;
}

function validate(form, fields, data) {
  let firstBad = null;

  for (const f of fields) {
    const group = form.querySelector(`[data-field="${f.name}"]`);
    clearError(group);
    if (group.hidden) continue; // hidden fields are skipped

    const v = data[f.name];
    let error = "";

    const empty = v == null || v === "" || (Array.isArray(v) && v.length === 0);
    if (f.required && empty) error = f.type === "checklist" ? "Choose at least one" : `${f.label} is required`;
    else if (!empty && f.type === "number" && f.min != null && v < f.min) error = `Must be at least ${f.min}`;
    else if (!empty && f.type === "number" && f.max != null && v > f.max) error = `Must be at most ${f.max}`;
    else if (!empty && f.type === "email" && !/^\S+@\S+\.\S+$/.test(v)) error = "Enter a valid email";
    else if (!empty && f.type === "url" && !/^https?:\/\/\S+$/.test(v)) error = "Enter a valid link (https://…)";
    else if (f.validate) error = f.validate(v, data) || "";

    if (error) {
      group.classList.add("has-error");
      group.querySelector(".field-msg").textContent = error;
      firstBad ??= group;
    }
  }

  if (firstBad) {
    firstBad.querySelector("input, select, textarea")?.focus();
    return false;
  }
  return true;
}

function clearError(group) {
  group.classList.remove("has-error");
  const msg = group.querySelector(".field-msg");
  if (msg) msg.textContent = "";
}
