import { useEffect, useState } from "react";
import { Link, Navigate, Route, Routes } from "react-router-dom";
import { logout, tryGetLoggedInUser } from "./managers/authManager";
import Login from "./components/Login";
import Register from "./components/Register";
import Calculator from "./components/Calculator";
import MyComps from "./components/MyComps";

export default function App() {
  const [loggedInUser, setLoggedInUser] = useState();

  useEffect(() => {
    tryGetLoggedInUser().then(setLoggedInUser);
  }, []);

  // undefined means the /me check hasn't come back yet — don't render routes
  // or a protected route would bounce to login before we know the answer
  if (loggedInUser === undefined) {
    return <p className="app muted">Loading...</p>;
  }

  return (
    <>
      <nav className="nav">
        <Link to="/">Calculator</Link>
        {loggedInUser ? (
          <>
            <Link to="/comps">My Comps</Link>
            <button
              className="btn btn-ghost nav-right"
              onClick={() => logout().then(setLoggedInUser)}
            >
              Log out ({loggedInUser.firstName})
            </button>
          </>
        ) : (
          <Link className="nav-right" to="/login">
            Log in
          </Link>
        )}
      </nav>

      <main className="app">
        <Routes>
          <Route
            path="/"
            element={loggedInUser ? <Calculator /> : <Navigate to="/login" />}
          />
          <Route
            path="/comps"
            element={loggedInUser ? <MyComps /> : <Navigate to="/login" />}
          />
          <Route
            path="/comps/:id/edit"
            // both routes render Calculator, so without a key React reuses the
            // instance and a loaded comp would linger on the blank calculator
            element={loggedInUser ? <Calculator key="edit" /> : <Navigate to="/login" />}
          />
          <Route path="/login" element={<Login setLoggedInUser={setLoggedInUser} />} />
          <Route path="/register" element={<Register setLoggedInUser={setLoggedInUser} />} />
          <Route path="*" element={<p className="muted">Not found</p>} />
        </Routes>
      </main>
    </>
  );
}
