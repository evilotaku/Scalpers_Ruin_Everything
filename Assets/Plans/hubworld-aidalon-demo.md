# Project Overview
- Game Title: Hubworld Aidalon
- High-Level Concept: An asymmetrical 2-player card game focused on building a 3x3 grid of hidden cards (Unforged) and performing "Delves" into the opponent's districts (Council, Network, Archives) to secure Agents.
- Players: 2 Players
- Inspiration / Reference Games: Hubworld (Earthborne Games)
- Tone / Art Direction: Cyberpunk / Futuristic
- Target Platform: PC
- Screen Orientation / Resolution: Landscape
- Render Pipeline: URP (or Built-in)

# Game Mechanics
## Core Gameplay Loop
1. **Main Phase**: Players alternate taking 1 action (Gain Shard, Draw, Stage, Shift, Play Moment, Use Ability, Delve) by spending Action tokens (⚡).
2. **Refresh Phase**: Reset actions, gain shards (up to limit), draw a card (up to limit), unexhaust cards, pass turn order.
3. **Winning**: Secure 3 enemy agents.
4. **Losing**: Draw from an empty Network (deck).

## Grid and Districts
- **Grid**: A 3x3 layout for each player. Rows: Front, Middle, Back. Columns (Paths) lead to Districts.
- **Districts**: Council (Hand), Network (Deck), Archives (Facedown Discard).
- **Staging**: Cards are placed facedown (Unforged).
- **Delving**: The attacker chooses a path and encounters each slot (Front -> Middle -> Back) before breaching the District.

## Controls and Input Methods
- Mouse/Touch input via UI Toolkit.
- Drag and drop (or click-to-select) for staging and shifting.
- Contextual menus for actions like Forging or using abilities.

# UI
- **UI Toolkit Implementation**:
    - **UXML**: Main screen layout with two 3x3 grid containers (Local vs Rival).
    - **USS**: Styling for card states (Forged face-up, Unforged face-down, Exhausted rotation/tint).
    - **Panels**:
        - Player Stats: Displays ⚡, ◇, 🔥, and score.
        - Council (Hand): A horizontal list of cards.
        - Action Bar: Buttons for Gain Shard, Draw, etc.
        - Delve Overlay: Highlights the chosen path and current encounter slot.

# Key Asset & Context
- **Namespace**: `hubworld`
- **Stats**:
    - `Actions` (⚡), `Shards` (◇), `Heat` (🔥), `Score` (Agents Secured).
- **Collection Keys**:
    - `Network`, `Council`, `Archives`, `Scrap`, `ScoreArea`.
    - `Grid_R_C` (3x3 grid indexing).
- **Core Classes**:
    - `HubworldGame`, `HubworldGameState`, `HubworldPlayer`.
    - `HubworldCard` (Agent, Obstacle, Source, Moment).
    - `HubworldUIController`: Monobehaviour that manages the UI Toolkit `VisualElement` tree and subscribes to game events.
- **Actions**:
    - `StageAction`, `DelveAction`, `BreachAction`, `RefreshAction`.

# Implementation Steps
1. **Setup Project Structure**:
    - Create `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/hubworld/`.
    - Create `hubworldDemo.asmdef` referencing `csbcgf` and `UnityEngine.UIElements`.
    - Role: developer | Dependencies: None | Parallelizable: No

2. **Define Constants and Card Types**:
    - Implement `HubworldStatKeys` and `HubworldCollectionKeys`.
    - Create `HubworldCard` base class and specific types.
    - Role: developer | Dependencies: Step 1 | Parallelizable: Yes

3. **Implement Game Logic**:
    - `HubworldGameState`, `HubworldPlayer`, and `HubworldGame`.
    - Initialize grids and stat pools.
    - Role: developer | Dependencies: Step 2 | Parallelizable: No

4. **Implement Actions and Delving**:
    - Core actions (Stage, Shift, Delve, Breach, Refresh).
    - Ensure reactive logic for `Confront` and `Discover` steps.
    - Role: developer | Dependencies: Step 3 | Parallelizable: No

5. **UI Development (UI Toolkit)**:
    - Create `HubworldGameUI.uxml` and `HubworldGameUI.uss`.
    - Define templates for Card elements.
    - Role: developer | Dependencies: Step 1 | Parallelizable: Yes

6. **UI Integration**:
    - Implement `HubworldUIController`.
    - Map `CardCollection` changes to UI list updates.
    - Handle Delve animations/visual state updates.
    - Role: developer | Dependencies: Steps 4, 5 | Parallelizable: No

# Verification & Testing
- **Unit Tests**:
    - Verify 3x3 grid initialization and card movement.
    - Verify Win/Loss conditions.
- **UI Testing**:
    - Verify cards flip visually when Forged.
    - Verify the 3x3 grid updates correctly when cards are shifted.
    - Manual playtest of a Delve sequence using UI buttons.
