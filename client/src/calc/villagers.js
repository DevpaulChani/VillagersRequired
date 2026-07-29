import { CIV_BONUSES } from "../data/civBonuses.js";

// Base gather rates in resource-per-second, ported from the proof-of-concept.
// MVP has no eco upgrades: food is plain Farm (the old FOOD[0]) and wood/gold
// are BASE with no UP or VIL multipliers applied.
const BASE_RATES = { food: 0.34, wood: 0.39, gold: 0.38 };

// No unit in the catalog costs stone, and Unit has no StoneCost column, so
// stone can't participate in the calculation at all.
export const RESOURCES = ["food", "wood", "gold"];

export function gatherRate(resource, civilizationId) {
  const civ = CIV_BONUSES[civilizationId] ?? {};
  let rate = BASE_RATES[resource];

  if (resource === "food") {
    if (civ.foodRate?.all) rate *= civ.foodRate.all;
    if (civ.foodRate?.farm) rate *= civ.foodRate.farm;
  } else if (civ.rate?.[resource]) {
    rate *= civ.rate[resource];
  }

  return rate;
}

// Civ discounts are keyed by unit name and never create a cost the unit
// didn't already have — a discount on a resource the unit doesn't use is a
// no-op, matching the proof-of-concept.
export function unitCost(unit, civilizationId) {
  const civ = CIV_BONUSES[civilizationId] ?? {};
  const cost = { food: unit.foodCost, wood: unit.woodCost, gold: unit.goldCost };
  const discount = civ.cost?.[unit.name];

  if (discount) {
    for (const resource of RESOURCES) {
      if (cost[resource] && discount[resource]) {
        cost[resource] = Math.round(cost[resource] * (1 - discount[resource]));
      }
    }
  }

  return cost;
}

// MVP uses base train times only — no Elite times, no multi-stage tiers.
export function trainTime(unit, civilizationId) {
  const civ = CIV_BONUSES[civilizationId] ?? {};
  return civ.trainMul
    ? unit.trainTimeSeconds * civ.trainMul
    : unit.trainTimeSeconds;
}

// Villagers needed to sustain constant production of every unit passed in,
// one production building each.
//
// Returns per-resource counts, their sum, and how much food per second the
// civ generates passively (Shu only) — the caller needs that last one to
// explain why the food number came out lower than the raw cost implies.
export function calculateVillagers(units, civilizationId) {
  const civ = CIV_BONUSES[civilizationId] ?? {};
  const totals = { food: 0, wood: 0, gold: 0 };

  for (const unit of units) {
    const cost = unitCost(unit, civilizationId);
    const seconds = trainTime(unit, civilizationId);

    for (const resource of RESOURCES) {
      if (cost[resource]) {
        totals[resource] +=
          cost[resource] / seconds / gatherRate(resource, civilizationId);
      }
    }
  }

  // Shu lumberjacks produce food alongside wood, offsetting food villagers.
  let foodGenerated = 0;
  if (civ.foodgen?.from === "wood" && totals.wood) {
    foodGenerated =
      totals.wood * gatherRate("wood", civilizationId) * civ.foodgen.f;
    totals.food = Math.max(
      0,
      totals.food - foodGenerated / gatherRate("food", civilizationId)
    );
  }

  return {
    totals,
    foodGenerated,
    total: RESOURCES.reduce((sum, resource) => sum + totals[resource], 0),
  };
}
