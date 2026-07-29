// Civilization bonuses, keyed by CivilizationId (matches the Civilization seed).
// Ported from the villagers-required proof-of-concept.
//
// MVP scope: civ techs are cut (no way to persist a tech selection on a saved
// comp), so tech-only fields (g2f, costAll, set, goldgen, foodback) are omitted.
// Civ-level goldgen is omitted too — the only one is Poles' stone-to-gold, and
// no unit in the catalog costs stone.
//
// Food is locked to plain Farm in MVP, so foodRate entries keyed to sheep,
// hunt, or forage never fire and are omitted. Britons, Franks, Mapuche, and
// Mongols therefore calculate the same as Generic.
//
// Cost discounts are keyed by unit NAME — names are unique and identical to
// the Unit seed, which keeps this a straight diff against the original.
export const CIV_BONUSES = {
  // Generic
  1: {
    note: "",
  },
  // Armenians
  2: {
    note: "No steady-state gather/cost bonus (Mule Cart cost/tech, Age-up timing, naval)",
  },
  // Aztecs
  3: {
    trainMul: 1 / 1.15,
    note: "Military trains +15% faster; Relics +33% gold (team bonus)",
  },
  // Berbers
  4: {
    cost: {
      "Scout Cavalry": { food: 0.2 },
      "Knight": { food: 0.2, gold: 0.2 },
      "Camel Scout": { food: 0.2, gold: 0.2 },
    },
    note: "Cavalry −20% (Imp)",
  },
  // Bengalis
  5: {
    note: "No steady-state gather/cost bonus (TC spawns vils on Age-up, elephant/naval combat)",
  },
  // Bohemians
  6: {
    note: "Mining/Blacksmith/Univ research cheaper (no gather change)",
  },
  // Bulgarians
  7: {
    note: "No steady-state gather/cost bonus (free Militia upgrades, cheap TC stone, Krepost)",
  },
  // Burmese
  8: {
    note: "No steady-state gather/cost bonus (free Lumber Camp tech research, infantry attack)",
  },
  // Britons
  9: {
    note: "Shepherds +25%",
  },
  // Burgundians
  10: {
    note: "Eco upgrades 1 age earlier, −33% food (not a gather rate)",
  },
  // Byzantines
  11: {
    cost: {
      "Spearman": { food: 0.25, wood: 0.25 },
      "Skirmisher": { food: 0.25, wood: 0.25 },
      "Genitour": { food: 0.25, wood: 0.25 },
      "Camel Scout": { food: 0.25, gold: 0.25 },
    },
    note: "Counter-units −25%",
  },
  // Celts
  12: {
    rate: { wood: 1.15 },
    note: "Lumberjacks +15%",
  },
  // Chinese
  13: {
    note: "Farms hold extra food (team bonus; longevity, gather rate unchanged)",
  },
  // Cumans
  14: {
    note: "Scout/Steppe Lancer/Cav Archer train +100% faster",
  },
  // Dravidians
  15: {
    cost: {
      "Mangonel": { wood: 0.33 },
      "Scorpion": { wood: 0.33 },
      "Bombard Cannon": { wood: 0.33 },
      "Siege Tower": { wood: 0.33 },
      "Trebuchet": { wood: 0.33 },
    },
    note: "Siege −33% wood",
  },
  // Ethiopians
  16: {
    note: "No steady-state gather/cost bonus (Age-up resource gifts, archer attack speed)",
  },
  // Franks
  17: {
    note: "Foragers +15%",
  },
  // Georgians
  18: {
    rate: { wood: 1.1, gold: 1.1, stone: 1.1 },
    foodRate: { all: 1.1 },
    note: "All gather +10% (near building)",
  },
  // Goths
  19: {
    cost: {
      "Militia": { food: 0.3, gold: 0.3 },
      "Spearman": { food: 0.3, wood: 0.3 },
      "Huskarl": { food: 0.3, gold: 0.3 },
      "Condottiero": { food: 0.3, gold: 0.3 },
    },
    note: "Infantry −30% food/gold (Imp)",
  },
  // Gurjaras
  20: {
    note: "Military food discount via Kshatriyas; Camel/Elephant train +25%",
  },
  // Hindustanis
  21: {
    cost: {
      "Villager": { food: 0.25 },
    },
    note: "Villagers −25% food (Imp)",
  },
  // Huns
  22: {
    cost: {
      "Cavalry Archer": { wood: 0.2, gold: 0.2 },
    },
    note: "Cav Archers −20% (Imp)",
  },
  // Incas
  23: {
    cost: {
      "Champi Scout": { food: 0.3 },
      "Spearman": { food: 0.3 },
      "Skirmisher": { food: 0.2 },
      "Genitour": { food: 0.2 },
      "Xolotl Warrior": { food: 0.2 },
      "Petard": { food: 0.2 },
      "Condottiero": { food: 0.3 },
      "Slinger": { food: 0.3 },
      "Kamayuk": { food: 0.3 },
    },
    note: "Infantry −20/30% food",
  },
  // Italians
  24: {
    cost: {
      "Hand Cannoneer": { food: 0.2, gold: 0.2 },
      "Bombard Cannon": { wood: 0.2, gold: 0.2 },
      "Fishing Ship": { wood: 0.15 },
      "Cannon Galleon": { wood: 0.2, gold: 0.2 },
    },
    note: "Gunpowder units −20%",
  },
  // Japanese
  25: {
    note: "No steady-state gather/cost bonus (cheaper eco-building research, faster fishing ships, infantry attack speed)",
  },
  // Jurchens
  26: {
    note: "No steady-state gather/cost bonus (cheaper siege upgrade research, mounted attack speed)",
  },
  // Khitans
  27: {
    note: "Pastures replace Farms (same gather rate); Skirm/Spear/Scout train +15%",
  },
  // Khmer
  28: {
    note: "Farmers need no dropoff building (no rate change in steady state); cheap Age-up",
  },
  // Koreans
  29: {
    rate: { stone: 1.2 },
    cost: {
      "Spearman": { wood: 0.5 },
      "Fire Lancer": { wood: 0.5 },
      "Archer": { wood: 0.5 },
      "Skirmisher": { wood: 0.5 },
      "Genitour": { wood: 0.5 },
      "Cavalry Archer": { wood: 0.5 },
      "Fire Galley": { wood: 0.2 },
      "Galley": { wood: 0.2 },
      "Turtle Ship": { wood: 0.2 },
      "War Wagon": { wood: 0.5 },
    },
    note: "Stone +20%; archers/spears −50% wood",
  },
  // Lithuanians
  30: {
    note: "No steady-state gather/cost bonus (TC food gift, unit speed, relic attack)",
  },
  // Magyars
  31: {
    cost: {
      "Scout Cavalry": { food: 0.15 },
    },
    note: "Scouts −15% food",
  },
  // Malay
  32: {
    cost: {
      "Battle Elephant": { food: 0.35, gold: 0.35 },
    },
    note: "Battle Elephants −35% (Imp)",
  },
  // Mapuche
  33: {
    note: "Foragers drop off +25% food",
  },
  // Malians
  34: {
    rate: { gold: 1.1 },
    note: "Gold miners +10%",
  },
  // Mayans
  35: {
    cost: {
      "Archer": { wood: 0.3, gold: 0.3 },
      "Plumed Archer": { wood: 0.29, gold: 0.29 },
    },
    note: "Archers −30% (Imp); resources last longer",
  },
  // Mongols
  36: {
    note: "Hunters +40% (boar/deer)",
  },
  // Muisca
  37: {
    note: "No steady-state gather/cost bonus (cheaper gold Age-up, settlements, monk faith)",
  },
  // Persians
  38: {
    note: "Town Centers/Docks work faster (not a gather rate)",
  },
  // Poles
  39: {
    note: "Stone miners generate gold (1 per 3 stone mined); no Gold Shaft Mining",
  },
  // Portuguese
  40: {
    cost: {
      "Militia": { gold: 0.2 },
      "Archer": { gold: 0.2 },
      "Cavalry Archer": { gold: 0.2 },
      "Hand Cannoneer": { gold: 0.2 },
      "Knight": { gold: 0.2 },
      "Monk": { gold: 0.2 },
      "Battering Ram": { gold: 0.2 },
      "Mangonel": { gold: 0.2 },
      "Scorpion": { gold: 0.2 },
      "Bombard Cannon": { gold: 0.2 },
      "Siege Tower": { gold: 0.2 },
      "Trebuchet": { gold: 0.2 },
      "Petard": { gold: 0.2 },
      "Trade Cart": { gold: 0.2 },
      "Fire Galley": { gold: 0.2 },
      "Galley": { gold: 0.2 },
      "Demolition Raft": { gold: 0.2 },
      "Cannon Galleon": { gold: 0.2 },
      "Caravel": { gold: 0.2 },
      "Organ Gun": { gold: 0.2 },
    },
    note: "All units −20% gold",
  },
  // Romans
  41: {
    rate: { wood: 1.05, gold: 1.05, stone: 1.05 },
    foodRate: { all: 1.05 },
    cost: {
      "Scorpion": { gold: 0.5 },
    },
    note: "All gather +5%; Scorpions −50% gold",
  },
  // Shu
  42: {
    foodgen: { from: "wood", f: 0.038 },
    note: "Lumberjacks generate food in addition to wood (~0.84/min each); archery techs cheap",
  },
  // Saracens
  43: {
    note: "No steady-state gather/cost bonus (market trading fee, camel/galley combat)",
  },
  // Spanish
  44: {
    note: "Builders faster; Blacksmith upgrades cost no gold (research only) — no unit/gather change",
  },
  // Sicilians
  45: {
    cost: {
      "Transport Ship": { wood: 0.5 },
    },
    note: "Farm upgrades give +125% food (farms last longer, gather rate unchanged); Transport −50% wood",
  },
  // Slavs
  46: {
    foodRate: { farm: 1.15 },
    cost: {
      "Battering Ram": { wood: 0.15, gold: 0.15 },
      "Mangonel": { wood: 0.15, gold: 0.15 },
      "Scorpion": { wood: 0.15, gold: 0.15 },
      "Siege Tower": { wood: 0.15, gold: 0.15 },
    },
    note: "Farms +15% food; Siege −15%",
  },
  // Tatars
  47: {
    note: "No steady-state gather/cost bonus (free Thumb Ring/Parthian Tactics, livestock last longer)",
  },
  // Teutons
  48: {
    note: "No steady-state gather/cost bonus (Farm wood discount, faster healing, conversion resistance)",
  },
  // Turks
  49: {
    rate: { gold: 1.25 },
    note: "Gold miners +25%",
  },
  // Tupi
  50: {
    note: "No steady-state gather/cost bonus (cheaper upgrade research, start resources)",
  },
  // Vikings
  51: {
    cost: {
      "Galley": { wood: 0.2, gold: 0.2 },
      "Demolition Raft": { wood: 0.2, gold: 0.2 },
      "Cannon Galleon": { wood: 0.2, gold: 0.2 },
      "Longboat": { wood: 0.2, gold: 0.2 },
    },
    note: "Warships −20%",
  },
  // Vietnamese
  52: {
    note: "Eco techs free wood & 2× faster (not a gather rate)",
  },
  // Wei
  53: {
    cost: {
      "Lou Chuan": { wood: 0.25, gold: 0.25 },
      "Traction Trebuchet": { wood: 0.25, gold: 0.25 },
    },
    note: "Traction Trebuchet & Lou Chuan −25%",
  },
  // Wu
  54: {
    note: "No steady-state gather/cost bonus (military buildings provide food on build, infantry regen)",
  },
};
