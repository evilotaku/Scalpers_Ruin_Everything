# Project Overview
- Game Title: Scalpers Ruin Everything (Marvel Snap Demo)
- High-Level Concept: A card game where players compete for power at three locations over 6 turns.
- Players: Single player vs AI (or local multiplayer for demo).
- Target Platform: PC (StandaloneWindows64).
- Render Pipeline: PC_RPAsset (likely URP or Built-in).
- Input System: New Input System.

# Game Mechanics
## Core Gameplay Loop
- Players draw cards, play them to one of three locations using Energy.
- Each turn, players submit their moves simultaneously.
- Locations reveal one by one during the first three turns.
- Cards are revealed and power is calculated.
- After 6 turns, the player winning more locations wins.

## Controls and Input Methods
- Mouse/Touch to drag cards (or click to play in this simplified demo).
- UI buttons for End Turn.

# UI
## SnapGameUI Layout Update
- Each location container will now have:
  1. Opponent Power Label (`P2Power`)
  2. Opponent Board (`P2Board`) - 2x2 Grid
  3. Location Card (`LocationCard`) - Middle card that reveals over turns
  4. Player Board (`P1Board`) - 2x2 Grid
  5. Player Power Label (`P1Power`)
- The boards will use a 2x2 grid layout.
- The clockwise filling order for the 2x2 grid (TL, TR, BR, BL) corresponds to internal collection indices as follows:
  - 0 -> TL (Index 0 in grid)
  - 1 -> TR (Index 1 in grid)
  - 2 -> BR (Index 3 in grid)
  - 3 -> BL (Index 2 in grid)

# Key Asset & Context
- `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/snap/implementation/UI/SnapGameUI.uxml`: Update layout.
- `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/snap/implementation/UI/SnapGameUI.uss`: Update styles for grids and location cards.
- `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/snap/implementation/UI/SnapGameUI.cs`: Update logic for populating grids and revealing locations.

# Implementation Steps
1. **Update Styles in SnapGameUI.uss**:
   - Create `.board-grid` class with `flex-direction: row`, `flex-wrap: wrap`, and dimensions for a 2x2 layout.
   - Create `.location-card` class for the middle card.
   - Add styling for revealed/unrevealed states.
   - Assigned role: developer
   - Dependencies: None

2. **Update Layout in SnapGameUI.uxml**:
   - Modify each `LocationX` element to include `P2Board`, `LocationCard`, and `P1Board`.
   - Remove the old `Board` element.
   - Assigned role: developer
   - Dependencies: Step 1

3. **Update Logic in SnapGameUI.cs**:
   - Update `UpdateLocationUI` to find and clear `P1Board` and `P2Board`.
   - Implement the clockwise mapping for card placement in the 2x2 grid.
   - Add logic to reveal the `LocationCard` based on `_game.State.CurrentTurn`.
   - Ensure the reveal happens at the start of the turn (Turn 1 -> Loc 0, Turn 2 -> Loc 1, Turn 3 -> Loc 2).
   - Assigned role: developer
   - Dependencies: Step 2

4. **Verify Implementation**:
   - Run the scene and ensure locations reveal correctly.
   - Play cards to locations and verify they fill in the clockwise pattern.
   - Assigned role: developer
   - Dependencies: Step 3

# Verification & Testing
- **Visual Check**: Open `SnapGameUI.uxml` in UI Builder to see the new structure.
- **Manual Test**: Play a game.
  - Turn 1: Only Location 1 should be revealed.
  - Turn 2: Location 2 reveals.
  - Turn 3: Location 3 reveals.
  - Play 4 cards to one location: verify order is Top-Left, Top-Right, Bottom-Right, Bottom-Left.
