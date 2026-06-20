const apiBaseUrl = "http://localhost:5282/api";

async function apiFetch(path, options = {}) {
    const response = await fetch(`${apiBaseUrl}/${path}`, {
        ...options,
        headers: {
            "Content-Type": "application/json",
            ...(options.headers || {})
        }
    });

    if (!response.ok) {
        let message = `HTTP ${response.status}`;
        try {
            const body = await response.json();
            message = body.detail || body.title || JSON.stringify(body);
        } catch {
            const text = await response.text();
            if (text) {
                message = text;
            }
        }
        throw new Error(message);
    }

    if (response.status === 204) {
        return null;
    }

    const text = await response.text();
    return text ? JSON.parse(text) : null;
}

function toNullableNumber(value) {
    return value === "" || value === null || value === undefined ? null : Number(value);
}

function toNullableString(value) {
    return value === "" || value === null || value === undefined ? null : value;
}

function toNullableDateTime(value) {
    return value ? new Date(value).toISOString() : null;
}

window.ParkingApi = {
    apiBaseUrl,
    apiFetch,
    toNullableNumber,
    toNullableString,
    toNullableDateTime
};
