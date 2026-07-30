const _apiUrl = "/api/auth";

// undefined = still checking, null = not logged in, object = logged in
// Anything but a 200 means no usable session: a cookie left over from before a
// database reset still authenticates, but /me 404s because its user is gone,
// and [ApiController] returns that as a ProblemDetails body that reads truthy.
export const tryGetLoggedInUser = () => {
  return fetch(_apiUrl + "/me").then((res) => (res.ok ? res.json() : null));
};

export const login = (email, password) => {
  return fetch(_apiUrl + "/login", {
    method: "POST",
    headers: {
      // the endpoint reads Basic auth off the Authorization header, not a JSON body
      Authorization: `Basic ${btoa(`${email}:${password}`)}`,
    },
  }).then((res) => {
    if (!res.ok) {
      throw new Error("Invalid email or password");
    }
    return tryGetLoggedInUser();
  });
};

export const logout = () => {
  return fetch(_apiUrl + "/logout").then(() => null);
};

// A rejected registration comes back as IdentityResult.Errors —
// [{ code, description }] — and the descriptions are already user-facing
// ("Passwords must have at least one lowercase ('a'-'z')."). Collapsing them
// into one generic message is what made a password complaint read as a
// duplicate email or username.
export const register = (userProfile) => {
  return fetch(_apiUrl + "/register", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(userProfile),
  }).then(async (res) => {
    if (!res.ok) {
      // Only a failed CreateAsync has that body — a 500 has no usable one
      const errors = await res.json().catch(() => null);
      throw new Error(
        Array.isArray(errors) && errors.length
          ? errors.map((e) => e.description).join(" ")
          : "Registration failed. Please try again."
      );
    }
    return tryGetLoggedInUser();
  });
};
