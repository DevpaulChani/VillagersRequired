import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { login } from "../managers/authManager";

export default function Login({ setLoggedInUser }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [failed, setFailed] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = (e) => {
    e.preventDefault();
    setFailed(false);
    login(email, password)
      .then((user) => {
        setLoggedInUser(user);
        navigate("/");
      })
      .catch(() => setFailed(true));
  };

  return (
    <form className="form" onSubmit={handleSubmit}>
      <h2>Log in</h2>
      {failed && <p className="error">Invalid email or password.</p>}
      <div className="field">
        <label htmlFor="email">Email</label>
        <input
          className="input"
          id="email"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
        />
      </div>
      <div className="field">
        <label htmlFor="password">Password</label>
        <input
          className="input"
          id="password"
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </div>
      <button className="btn btn-primary" type="submit">
        Log in
      </button>
      <p className="form-alt">
        Not registered? <Link to="/register">Register</Link>
      </p>
    </form>
  );
}
