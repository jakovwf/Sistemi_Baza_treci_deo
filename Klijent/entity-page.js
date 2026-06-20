const { apiFetch } = window.ParkingApi;
const { entities, normalizeDetailForForm } = window.ParkingEntities;

const entity = entities[window.entityKey];
let rows = [];
let editingId = null;
let selectedRow = null;

const title = document.querySelector("#viewTitle");
const statusText = document.querySelector("#status");
const result = document.querySelector("#result");
const form = document.querySelector("#entityForm");
const formTitle = document.querySelector("#formTitle");
const message = document.querySelector("#message");
const extraActions = document.querySelector("#extraActions");

init();

async function init() {
    title.textContent = entity.title;
    document.title = `${entity.title} - Pametni parking`;
    buildForm();
    buildExtraActions();
    form.addEventListener("submit", saveEntity);
    document.querySelector("#resetForm")?.addEventListener("click", resetForm);
    await loadList();
}

async function loadList(path = entity.listPath) {
    setStatus("Ucitavanje...");
    clearMessage();
    try {
        const data = await apiFetch(path);
        rows = Array.isArray(data) ? data : [data];
        renderTable(rows);
        setStatus(`${rows.length} zapisa`);
    } catch (error) {
        showError(error.message);
        setStatus("Greska");
    }
}

function buildForm() {
    if (entity.readOnly) {
        form.innerHTML = '<p class="muted">Ovaj pregled nema endpoint-e za dodavanje, izmenu ili brisanje.</p>';
        return;
    }

    const fields = entity.fields.map((field) => {
        const common = `id="${field.name}" name="${field.name}" ${field.required ? "required" : ""}`;
        const value = field.defaultValue ? ` value="${escapeHtml(field.defaultValue)}"` : "";
        const control = field.textarea
            ? `<textarea ${common}></textarea>`
            : `<input ${common} type="${field.type || "text"}" step="${field.step || ""}"${value}>`;
        return `<label><span>${escapeHtml(field.label)}</span>${control}</label>`;
    }).join("");

    form.innerHTML = `${fields}
        <div class="form-actions">
            <button type="submit">${entity.saveLabel || "Sacuvaj"}</button>
            <button type="button" id="resetForm" class="secondary">Ocisti</button>
        </div>`;
}

function buildExtraActions() {
    const actions = entity.extraActions || [];
    extraActions.innerHTML = "";
    for (const action of actions) {
        const button = document.createElement("button");
        button.type = "button";
        button.textContent = action.label;
        button.addEventListener("click", async () => runExtraAction(action));
        extraActions.appendChild(button);
    }
}

async function runExtraAction(action) {
    if (action.patchPrompt) {
        if (!selectedRow) {
            showError("Prvo izaberi red iz tabele.");
            return;
        }
        const value = prompt(action.patchPrompt);
        if (value === null || value === "") {
            return;
        }
        try {
            await apiFetch(action.path(selectedRow[entity.idField]), {
                method: "PATCH",
                body: JSON.stringify(action.body ? action.body(value) : value)
            });
            showSuccess("Akcija je uspesno izvrsena.");
            await loadList();
        } catch (error) {
            showError(error.message);
        }
        return;
    }

    const value = action.needsValue ? prompt(action.needsValue) : null;
    if (action.needsValue && !value) {
        return;
    }
    await loadList(action.path(value));
}

function renderTable(data) {
    if (data.length === 0) {
        result.innerHTML = '<p class="empty">Nema podataka.</p>';
        return;
    }

    const columns = [...new Set(data.flatMap((row) => Object.keys(row)))];
    const head = columns.map((column) => `<th>${escapeHtml(column)}</th>`).join("");
    const body = data.map((row) => {
        const id = row[entity.idField];
        const cells = columns.map((column) => `<td>${formatValue(row[column])}</td>`).join("");
        const actions = `<td class="actions">
            ${entity.detailPath ? `<button type="button" data-action="details" data-id="${id}">Detalji</button>` : ""}
            ${!entity.readOnly ? `<button type="button" data-action="edit" data-id="${id}">Izmeni</button>
            <button type="button" data-action="delete" data-id="${id}" class="danger">Obrisi</button>` : ""}
        </td>`;
        return `<tr data-id="${id}">${cells}${actions}</tr>`;
    }).join("");

    result.innerHTML = `<table><thead><tr>${head}<th>Akcije</th></tr></thead><tbody>${body}</tbody></table>`;
    result.querySelectorAll("button[data-action]").forEach((button) => {
        button.addEventListener("click", () => handleRowAction(button.dataset.action, button.dataset.id));
    });
}

async function handleRowAction(action, id) {
    selectedRow = rows.find((row) => String(row[entity.idField]) === String(id));
    if (action === "delete") {
        await deleteEntity(id);
        return;
    }
    if (action === "details") {
        await showDetails(id);
        return;
    }
    await editEntity(id);
}

async function showDetails(id) {
    try {
        const detail = await apiFetch(resolvePath(entity.detailPath, id, selectedRow));
        const formatted = JSON.stringify(detail, null, 2);
        message.className = "message details";
        message.innerHTML = `<strong>Detalji</strong><pre>${escapeHtml(formatted)}</pre>`;
    } catch (error) {
        showError(error.message);
    }
}

async function editEntity(id) {
    try {
        const detail = entity.detailPath ? await apiFetch(resolvePath(entity.detailPath, id, selectedRow)) : selectedRow;
        editingId = id;
        formTitle.textContent = `Izmena: ${entity.title}`;
        fillForm(normalizeDetailForForm(entity, detail));
        form.scrollIntoView({ behavior: "smooth", block: "start" });
    } catch (error) {
        showError(error.message);
    }
}

async function deleteEntity(id) {
    if (!confirm("Da li sigurno zelis da obrises zapis?")) {
        return;
    }
    try {
        await apiFetch(resolvePath(entity.deletePath, id), { method: "DELETE" });
        showSuccess("Zapis je obrisan.");
        resetForm();
        await loadList();
    } catch (error) {
        showError(error.message);
    }
}

async function saveEntity(event) {
    event.preventDefault();
    if (entity.readOnly) {
        return;
    }

    const values = readFormValues();
    const id = entity.resolveId ? entity.resolveId(values, editingId) : editingId;
    if ((editingId || entity.createMethod === "PUT") && !id) {
        showError("Nedostaje ID za izmenu.");
        return;
    }

    const payload = entity.payload ? entity.payload(values, editingId) : values;
    const method = editingId ? "PUT" : (entity.createMethod || "POST");
    const pathFactory = editingId ? entity.updatePath : entity.createPath;
    if (!pathFactory) {
        showError("Ovaj entitet nema endpoint za dodavanje.");
        return;
    }

    try {
        await apiFetch(resolvePath(pathFactory, id, payload), {
            method,
            body: JSON.stringify(payload)
        });
        showSuccess("Zapis je sacuvan.");
        resetForm();
        await loadList();
    } catch (error) {
        showError(error.message);
    }
}

function readFormValues() {
    const values = {};
    for (const field of entity.fields) {
        const input = form.elements[field.name];
        const raw = input ? input.value.trim() : "";
        const convert = field.convert || toDefaultValue;
        values[field.name] = convert(raw);
    }
    return values;
}

function fillForm(data) {
    for (const field of entity.fields) {
        const input = form.elements[field.name];
        if (!input) continue;
        input.value = data[field.name] ?? field.defaultValue ?? "";
        input.disabled = Boolean(field.lockOnEdit && editingId);
    }
}

function resetForm() {
    editingId = null;
    selectedRow = null;
    formTitle.textContent = `Dodavanje / izmena: ${entity.title}`;
    if (!entity.readOnly) {
        form.reset();
        for (const field of entity.fields) {
            const input = form.elements[field.name];
            if (!input) continue;
            input.disabled = false;
            if (field.defaultValue) input.value = field.defaultValue;
        }
    }
    clearMessage();
}

function resolvePath(pathOrFactory, id, data) {
    return typeof pathOrFactory === "function" ? pathOrFactory(id, data) : pathOrFactory;
}

function toDefaultValue(value) {
    return value === "" ? null : value;
}

function setStatus(text) {
    statusText.textContent = text;
}

function showSuccess(text) {
    message.className = "message success";
    message.textContent = text;
}

function showError(text) {
    message.className = "message error";
    message.textContent = text;
}

function clearMessage() {
    message.className = "message";
    message.textContent = "";
}

function formatValue(value) {
    if (value === null || value === undefined) {
        return "";
    }
    if (typeof value === "object") {
        return escapeHtml(JSON.stringify(value));
    }
    return escapeHtml(String(value));
}

function escapeHtml(value) {
    return String(value)
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}
