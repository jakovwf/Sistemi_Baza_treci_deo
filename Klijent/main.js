const apiBaseUrl = "http://localhost:5282/api";
const result = document.querySelector("#result");
const statusText = document.querySelector("#status");
const viewTitle = document.querySelector("#viewTitle");
const buttons = document.querySelectorAll("[data-endpoint]");

buttons.forEach((button) => {
    button.addEventListener("click", () => loadEndpoint(button.dataset.endpoint, button.textContent));
});

async function loadEndpoint(endpoint, title) {
    const url = `${apiBaseUrl}/${endpoint}`;

    viewTitle.textContent = title;
    statusText.textContent = "Ucitavanje...";
    result.innerHTML = "";

    try {
        const response = await fetch(url);
        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`);
        }

        const data = await response.json();
        renderTable(Array.isArray(data) ? data : [data]);
        statusText.textContent = `${Array.isArray(data) ? data.length : 1} zapisa`;
    } catch (error) {
        statusText.textContent = "Greska";
        result.innerHTML = `<pre>${escapeHtml(error.message)}</pre>`;
    }
}

function renderTable(rows) {
    if (rows.length === 0) {
        result.textContent = "Nema podataka.";
        return;
    }

    const columns = [...new Set(rows.flatMap((row) => Object.keys(row)))];
    const head = columns.map((column) => `<th>${escapeHtml(column)}</th>`).join("");
    const body = rows.map((row) => {
        const cells = columns.map((column) => `<td>${formatValue(row[column])}</td>`).join("");
        return `<tr>${cells}</tr>`;
    }).join("");

    result.innerHTML = `<table><thead><tr>${head}</tr></thead><tbody>${body}</tbody></table>`;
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
    return value
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}
