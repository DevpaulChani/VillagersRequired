import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  getCivilizations,
  getUnitCategories,
  getUnits,
} from "../managers/gameManager";
import {
  createComposition,
  getComposition,
  updateComposition,
} from "../managers/compositionManager";
import { calculateVillagers, gatherRate, RESOURCES } from "../calc/villagers";
import { CIV_BONUSES } from "../data/civBonuses.js";

// Generic — the civ the calculator starts on, and the one with an empty
// CIV_BONUSES entry, so an unpicked civ calculates off the base rates.
const GENERIC_CIVILIZATION_ID = 1;

const RESOURCE_COLORS = {
  food: "var(--food)",
  wood: "var(--wood)",
  gold: "var(--gold)",
};

// "50F 20G" — mirrors the proof-of-concept's cost label
const costLabel = (unit) => {
  const parts = [];
  if (unit.foodCost) parts.push(`${unit.foodCost}F`);
  if (unit.woodCost) parts.push(`${unit.woodCost}W`);
  if (unit.goldCost) parts.push(`${unit.goldCost}G`);
  return parts.join(" ");
};

export default function Calculator() {
  const [units, setUnits] = useState([]);
  const [categories, setCategories] = useState([]);
  const [civilizations, setCivilizations] = useState([]);
  const [selectedIds, setSelectedIds] = useState(new Set());
  const [civilizationId, setCivilizationId] = useState(GENERIC_CIVILIZATION_ID);
  const [name, setName] = useState("");
  const [error, setError] = useState("");
  const navigate = useNavigate();
  // undefined on "/", the comp's id on "/comps/:id/edit" — this is the only
  // thing that tells the two modes apart
  const { id } = useParams();

  useEffect(() => {
    Promise.all([getUnits(), getUnitCategories(), getCivilizations()])
      .then(([u, c, civs]) => {
        setUnits(u);
        setCategories(c);
        setCivilizations(civs);
      })
      .catch((loadError) => setError(loadError.message));
  }, []);

  // Only the edit route has an id. Going back to "/" doesn't need to clear
  // anything — the key on the edit route in App.jsx remounts this component,
  // so state starts fresh on its own.
  useEffect(() => {
    if (!id) {
      return;
    }

    getComposition(id)
      .then((comp) => {
        setName(comp.name);
        setCivilizationId(comp.civilizationId);
        setSelectedIds(new Set(comp.compositionUnits.map((cu) => cu.unitId)));
      })
      .catch((loadError) => setError(loadError.message));
  }, [id]);

  const toggleUnit = (unitId) => {
    setSelectedIds((prev) => {
      const next = new Set(prev);
      if (next.has(unitId)) {
        next.delete(unitId);
      } else {
        next.add(unitId);
      }
      return next;
    });
  };

  const save = () => {
    setError("");
    const composition = {
      name: name.trim(),
      civilizationId,
      compositionUnits: [...selectedIds].map((unitId) => ({ unitId })),
    };

    const saved = id
      ? updateComposition(id, composition)
      : createComposition(composition);

    saved
      .then(() => navigate("/comps"))
      .catch((saveError) => setError(saveError.message));
  };

  // error is otherwise only rendered inside the results block, which this guard
  // returns before — so a failed load has to surface it here or it never shows.
  if (!units.length) {
    return error ? <p className="error">{error}</p> : <p>Loading...</p>;
  }

  const selectedUnits = units.filter((u) => selectedIds.has(u.id));
  const { totals, total, foodGenerated } = calculateVillagers(
    selectedUnits,
    civilizationId
  );
  // 29 of the 54 civs bonus nothing the calc models (techs, combat, Age-up
  // timing, non-Farm food), so they compute identically to Generic. The note is
  // what explains an unchanged number to someone who just picked one of them.
  const civNote = CIV_BONUSES[civilizationId]?.note;
  // Matches the proof-of-concept: a resource nothing costs gets no row at all,
  // and every bar is scaled against the largest row rather than the total.
  const shownResources = RESOURCES.filter((r) => totals[r] > 1e-3);
  const maxTotal = Math.max(...RESOURCES.map((r) => totals[r]));

  return (
    <div>
      <h1>Villagers required</h1>
      <p className="lede">
        Villagers needed to sustain constant production. Pick units to see the
        requirement.
      </p>

      {/* Results lead the page — the answer is the point of the tool, and the
          unit grid below is long enough to push it off-screen otherwise. */}
      <div className="res">
        <div className="rh">
          <div className="t">Villagers needed</div>
          <div className="s">
            constant production — one production building per unit
          </div>
        </div>

        {selectedUnits.length === 0 ? (
          <p className="empty">Select units to see villager requirements.</p>
        ) : (
          <>
            {selectedUnits.map((unit) => (
              <div className="uc" key={unit.id}>
                <div className="ucn">
                  {unit.name}
                  <button
                    type="button"
                    className="x"
                    onClick={() => toggleUnit(unit.id)}
                    aria-label={`Remove ${unit.name}`}
                  >
                    &times;
                  </button>
                </div>
                <span className="uc-meta">
                  {costLabel(unit)} · {unit.trainTimeSeconds}s
                </span>
              </div>
            ))}

            {/* Counts are fractional on purpose — a villager can be split across
                resources, so rounding up per row would overstate the total.
                Rows for resources nothing costs are dropped rather than shown
                as 0.0, and each bar is drawn relative to the largest row. */}
            {shownResources.map((resource) => (
              <div className="row" key={resource}>
                <div
                  className="ic"
                  style={{ background: RESOURCE_COLORS[resource] }}
                >
                  {resource[0].toUpperCase()}
                </div>
                <div className="rl">
                  {resource[0].toUpperCase() + resource.slice(1)}
                </div>
                <div className="rr">
                  {gatherRate(resource, civilizationId).toFixed(3)}/s
                </div>
                <div className="bar">
                  <i
                    style={{
                      width: `${(totals[resource] / maxTotal) * 100}%`,
                      background: RESOURCE_COLORS[resource],
                    }}
                  />
                </div>
                <div className="rn">{totals[resource].toFixed(1)}</div>
              </div>
            ))}

            {/* Without this the food row just comes out lower than the costs
                imply, with nothing on screen saying why. */}
            {foodGenerated > 0 && (
              <p className="civ-effect">
                Wood gatherers also produce {foodGenerated.toFixed(2)} food/s,
                lowering the food villagers needed.
              </p>
            )}

            <div className="total">
              <span>Total villagers</span>
              <b>{total.toFixed(1)}</b>
            </div>

            {/* Saving only makes sense with units selected, so this lives inside
                the results block rather than being disabled at the top */}
            <div className="save">
              <input
                className="input"
                value={name}
                onChange={(e) => setName(e.target.value)}
                placeholder="Comp name"
              />
              <button
                type="button"
                className="btn btn-primary"
                onClick={save}
                disabled={!name.trim()}
              >
                {id ? "Save Changes" : "Save"}
              </button>
              {error && <span className="error">{error}</span>}
            </div>
          </>
        )}
      </div>

      <hr />

      {/* Options run in the id order the API returns, which keeps Generic
          first rather than sorting it into the G's. */}
      <div className="civ">
        <label className="label" htmlFor="civ">
          Civilization
        </label>
        <select
          id="civ"
          className="input civ-select"
          value={civilizationId}
          onChange={(e) => setCivilizationId(Number(e.target.value))}
        >
          {civilizations.map((civ) => (
            <option key={civ.id} value={civ.id}>
              {civ.name}
            </option>
          ))}
        </select>
        {civNote && <p className="civ-note">{civNote}</p>}
      </div>

      {/* <details> rather than a state-driven toggle — collapsing is purely
          presentational, and the native element brings keyboard and
          screen-reader behaviour with it. */}
      {categories.map((category) => (
        <details className="cat" key={category.id} open>
          <summary className="label">{category.name}</summary>
          <div className="grid">
            {units
              .filter((u) => u.unitCategoryId === category.id)
              .map((unit) => {
                const on = selectedIds.has(unit.id);
                return (
                  <button
                    key={unit.id}
                    type="button"
                    className={on ? "u on" : "u"}
                    onClick={() => toggleUnit(unit.id)}
                    aria-pressed={on}
                  >
                    <span className="n">{unit.name}</span>
                    <span className="c">{costLabel(unit)}</span>
                  </button>
                );
              })}
          </div>
        </details>
      ))}
    </div>
  );
}
