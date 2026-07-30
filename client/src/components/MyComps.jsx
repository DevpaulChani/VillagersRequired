import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { deleteComposition, getCompositions } from "../managers/compositionManager";

export default function MyComps() {
  // undefined until the fetch comes back, so the empty state doesn't flash
  const [comps, setComps] = useState();
  const [deleteError, setDeleteError] = useState("");
  // separate from deleteError — a failed load has no table to render it beside
  const [loadError, setLoadError] = useState("");

  useEffect(() => {
    getCompositions()
      .then(setComps)
      .catch((error) => setLoadError(error.message));
  }, []);

  const remove = (comp) => {
    if (!window.confirm(`Delete "${comp.name}"?`)) {
      return;
    }

    setDeleteError("");
    deleteComposition(comp.id)
      // drop the row locally — the server has nothing else to tell us
      .then(() => setComps((prev) => prev.filter((c) => c.id !== comp.id)))
      .catch((error) => setDeleteError(error.message));
  };

  if (comps === undefined) {
    return loadError ? (
      <p className="error">{loadError}</p>
    ) : (
      <p className="muted">Loading...</p>
    );
  }

  return (
    <div>
      <h1 className="page-title">My Comps</h1>
      {deleteError && <p className="error">{deleteError}</p>}

      {comps.length === 0 ? (
        <p className="empty-box">No saved comps yet.</p>
      ) : (
        <div className="panel">
          <table className="ftab">
            <thead>
              <tr>
                <th>Comp Name</th>
                <th>Civilization</th>
                <th>Units</th>
                <th className="col-actions"></th>
              </tr>
            </thead>
            <tbody>
              {comps.map((comp) => (
                <tr key={comp.id}>
                  <td>{comp.name}</td>
                  <td>{comp.civilization.name}</td>
                  <td className="col-units">
                    {comp.compositionUnits.map((cu) => cu.unit.name).join(", ")}
                  </td>
                  <td className="col-actions">
                    <Link className="btn btn-sm" to={`/comps/${comp.id}/edit`}>
                      Edit
                    </Link>{" "}
                    <button
                      type="button"
                      className="btn btn-sm btn-danger"
                      onClick={() => remove(comp)}
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Outside the conditional above — the empty state is where this is
          most useful, so it can't live inside the table branch. */}
      <div className="page-actions">
        <Link className="btn btn-primary" to="/">
          Create a comp
        </Link>
      </div>
    </div>
  );
}
