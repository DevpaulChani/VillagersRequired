const _apiUrl = "/api/composition";

export const getCompositions = () => {
  return fetch(_apiUrl).then((res) => {
    if (!res.ok) {
      throw new Error(`GET ${_apiUrl} failed: ${res.status}`);
    }
    return res.json();
  });
};

export const getComposition = (id) => {
  return fetch(`${_apiUrl}/${id}`).then((res) => {
    if (!res.ok) {
      throw new Error(`GET ${_apiUrl}/${id} failed: ${res.status}`);
    }
    return res.json();
  });
};

// composition is { name, civilizationId, compositionUnits: [{ unitId }] } — the
// server fills in UserProfileId from the cookie, plus the building count
export const createComposition = (composition) => {
  return fetch(_apiUrl, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(composition),
  }).then((res) => {
    if (!res.ok) {
      throw new Error(`POST ${_apiUrl} failed: ${res.status}`);
    }
    return res.json();
  });
};

// PUT and DELETE return 204, so there is no body to read
export const updateComposition = (id, composition) => {
  return fetch(`${_apiUrl}/${id}`, {
    method: "PUT",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(composition),
  }).then((res) => {
    if (!res.ok) {
      throw new Error(`PUT ${_apiUrl}/${id} failed: ${res.status}`);
    }
  });
};

export const deleteComposition = (id) => {
  return fetch(`${_apiUrl}/${id}`, { method: "DELETE" }).then((res) => {
    if (!res.ok) {
      throw new Error(`DELETE ${_apiUrl}/${id} failed: ${res.status}`);
    }
  });
};
