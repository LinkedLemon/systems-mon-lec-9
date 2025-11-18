# PockyMan Battle System

A turn-based battle system built in Unity with a retro Commodore 64 terminal interface.

## Project Overview

This is a simplified Pokemon-style battle system designed for teaching game design and balance. Players select a PockyMan, battle through encounters, earn item rewards, and progress through an encounter flow.

## Setup Instructions

### Requirements
- Unity 2021.3 or later
- TextMeshPro package (should auto-import)

### Getting Started
1. Open the project in Unity
2. Load the `StartScene` (located in `Assets/Scenes/`)
3. Press Play to start the game
4. Interact through the Commodore terminal interface

## How to Play

### Game Flow
1. Type `START` to begin
2. Select your PockyMan by typing its name (e.g., `FIRELIZARD`)
3. In battle:
   - Type `1` for Attack 1
   - Type `2` for Attack 2
   - Type `STATS` to view detailed stats
4. After winning, choose an item reward (type `1` or `2`)
5. Progress through all encounters to win

### Battle Mechanics
- **Turn Order**: Determined by Speed stat (higher Speed goes first)
- **Damage**: `(Attack Power - Defense) × Type Effectiveness`
- **Accuracy**: Each attack has a % chance to miss
- **Type Effectiveness**: Fire > Grass > Water > Fire (etc.)

## Modifying Game Data

### CSV Data Files
All game data is stored in CSV files located at:
- **PockyMan Stats**: `Assets/Resources/Spreadsheets/pockyman_roster.csv`
- **Items**: `Assets/Resources/Spreadsheets/items.csv`
- **Type Chart**: `Assets/Resources/Spreadsheets/type_chart.csv`

### CSV Format

#### PockyMan Roster
```csv
Name,HP,Attack,Defense,Speed,Type,IsPlayerOption,Description,Attack1Name,Attack1Power,Attack1Accuracy,Attack2Name,Attack2Power,Attack2Accuracy
FireLizard,50,50,50,50,Fire,true,An angry orange lizard...,Attack 1,60,100,Attack 2,60,100
```

- **IsPlayerOption**: `true` for starter PockyMan, `false` for enemies only
- **Attack Power**: Higher = more damage (formula: Power - Defense)
- **Attack Accuracy**: 0-100 (percentage chance to hit)

#### Items
```csv
ItemID,Name,EffectType,EffectValue,Description
1,Potion,HealHP,20,Restores 20 HP
2,Power Boost,BoostAttack,10,Permanently increases Attack by 10
```

**Effect Types**:
- `HealHP` - Restores HP
- `BoostAttack` - Permanent attack increase
- `BoostDefense` - Permanent defense increase
- `BoostSpeed` - Permanent speed increase
- `BoostMaxHP` - Permanent max HP increase
- `BoostAll` - Boosts Attack/Defense/Speed

### Importing CSV Changes

**IMPORTANT**: After editing CSV files, you MUST import them to update the game:

1. In Unity, click menu: `PockyMan → Import CSV Data`
2. Check console for import confirmation
3. ScriptableObject assets are updated in-place

CSV files are the **source of truth** - always edit CSVs, then reimport.

## Creating Encounters

### EncounterFlow Setup
1. Right-click in Project window: `Create → PockyMan → Encounter Flow`
2. Name it (e.g., `MainGameFlow`)
3. In Inspector:
   - Set Flow Name
   - Add encounters to the list
4. For each encounter:
   - **PockyMan**: Drag a PockyMan asset from `Resources/PockyMon/`
   - **Stat Modifier**: Add to base stats (0 = normal, 10 = +10 to all stats)
   - **Intro Text**: Custom message (or leave empty for default)
   - **Result Text**: Victory message (or leave empty for default)
   - **Item Reward Pool**: Drag item assets (or leave empty for all items)

### Assigning EncounterFlow
1. Find the `PockyManGameBehavior` component in the scene
2. Drag your EncounterFlow asset into the `Starting Flow` field

## Bland Stats for Balancing

The project includes `pockyman_roster_bland.csv` with all stats set to 50. This removes variable advantages and lets students focus on:
- Attack design (power vs accuracy tradeoffs)
- Type effectiveness balancing
- Item reward progression

Use this as a starting point for balancing exercises!

## Architecture Notes

### ScriptableObject-Based
- **PockyMan, Items, TypeChart** are all ScriptableObject assets
- Generated from CSVs via the importer
- Easy to drag-and-drop in Unity Inspector
- Students can experiment without breaking CSVs

### Runtime vs Static Data
- **PockyManData** (ScriptableObject) = static template
- **RuntimePockyManInstance** = runtime state (current HP, modified stats)
- This separation prevents modifying asset files during gameplay

## Status Display

Top status bar shows:
- **Left**: Current encounter progress (ENCOUNTER 1/5)
- **Center**: Enemy name and HP (FIRELIZARD 50/50)
- **Right**: Your health (HEALTH: 50/50)

## Tips for Students

1. **Start with bland stats** - Focus on one variable at a time
2. **Test type chart** - Make sure effectiveness feels right
3. **Balance attacks** - High power + low accuracy vs guaranteed weak hits
4. **Item progression** - Rewards should feel meaningful but not game-breaking
5. **CSV is king** - Always edit CSVs, then reimport

## Troubleshooting

**Assets not updating after CSV changes?**
- Run `PockyMan → Import CSV Data` menu item

**Encounter not loading?**
- Check EncounterFlow has PockyMan assigned (not null)
- Verify PockyMan name matches asset name

**Battle not starting?**
- Make sure IsPlayerOption = true for starter PockyMan
- Check console for errors

---

Built for teaching game design and balance. Have fun and break things!
