const _apiUrl = "/api";

export const getUnits = () => {
  return fetch(_apiUrl + "/unit").then((res) => {
    if (!res.ok) {
      throw new Error(`GET ${_apiUrl}/unit failed: ${res.status}`);
    }
    return res.json();
  });
};

export const getUnitCategories = () => {
  return fetch(_apiUrl + "/unitcategory").then((res) => {
    if (!res.ok) {
      throw new Error(`GET ${_apiUrl}/unitcategory failed: ${res.status}`);
    }
    return res.json();
  });
};

export const getCivilizations = () => {
  return fetch(_apiUrl + "/civilization").then((res) => {
    if (!res.ok) {
      throw new Error(`GET ${_apiUrl}/civilization failed: ${res.status}`);
    }
    return res.json();
  });
};
