const _apiUrl = "/api";

export const getUnits = () => {
  return fetch(_apiUrl + "/unit").then((res) => res.json());
};

export const getUnitCategories = () => {
  return fetch(_apiUrl + "/unitcategory").then((res) => res.json());
};

export const getCivilizations = () => {
  return fetch(_apiUrl + "/civilization").then((res) => res.json());
};
