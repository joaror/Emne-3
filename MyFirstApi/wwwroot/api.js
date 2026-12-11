// HTTP-hjelpere: her kan vi senere bytte fetch med f.eks. Axios.
async function callApi(path, options = {}) {
    const response = await fetch(path, { cache: 'no-store', ...options });
    if (!response.ok)
        throw new Error(`${options.method ?? 'GET'} ${path} ga HTTP ${response.status}`);
    if (response.status === 204) return null; // POST /personer har ingen body.
    return await response.json();
}

function apiGet(path) {
    return callApi(path);
}

function apiPost(path, data) {
    return callApi(path, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
}

function apiDelete(path) {
    return callApi(path, {
        method: 'DELETE',
    })
}

function apiPatch(path, data) {
    return callApi(path, {
        method: 'PATCH',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
}

// Domene-spesifikke API-funksjoner. De kjenner IKKE frontends model.
function getPeople() {
    return apiGet('/personer');
}

function addPerson(person) {
    return apiPost('/personer', person);
}

function deletePerson(id) {
    return apiDelete('/personer/' + id);
}

function updatePerson(id, person) {
    return apiPatch('/personer/' + id, person);
}
