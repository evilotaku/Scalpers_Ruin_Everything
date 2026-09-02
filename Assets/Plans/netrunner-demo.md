# Project Overview
- Game Title: Hubworld Aidalon
- High-Level Concept: An asymmetrical card game demo based on the BattleCardGameFramework, inspired by the mechanics of Android Netrunner. One player acts as the Corporation (Corp) defending servers, while the other acts as the Runner attempting to breach them.
- Players: 2 (1 Corp vs 1 Runner)
- Inspiration / Reference Games: Android Netrunner, Earthborne Games' Hubworld: Aidalon.
- Tone / Art Direction: Cyberpunk / Sci-fi (Console-based demo).
- Target Platform: PC (Console Output).
- Render Pipeline: N/A (Console Demo).

# Game Mechanics
## Core Gameplay Loop
1. **Turn Start**: Active player resets their "Clicks" (action points). Corp performs a mandatory draw.
2. **Action Phase**: Players spend Clicks to perform actions:
    - **Shared**: Draw a card, Gain 1 Credit, Play a card.
    - **Corp**: Advance a card (spend click + credit), Purge virus counters.
    - **Runner**: Make a "Run" on a Corp server.
3. **Turn End**: Discard down to hand size limit.

## Controls and Input Methods
- Console-based command input (e.g., "D" for Draw, "C" for Credits, "R" for Run).

# UI
- Console output displaying:
    - Player Stats (Clicks, Credits, Score).
    - Corp Servers (HQ, R&D, Archives, Remotes) and protecting ICE.
    - Runner's Rig (Programs, Hardware, Resources) and Grip (Hand).
    - Action log.

# Key Asset & Context
- **Namespace**: `aidalon`
- **Folder**: `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/aidalon/`
- **Core Classes**:
    - `AidalonGame`: Inherits from `Game<AidalonGameState>`.
    - `AidalonGameState`: Inherits from `GameState`.
    - `AidalonPlayer`: Base player class.
    - `AidalonCorpPlayer` & `AidalonRunnerPlayer`: Role-specific player classes.
    - `AidalonCard`: Base card class.
    - `AidalonCorpCard` & `AidalonRunnerCard`: Role-specific card types.
- **Actions**:
    - `AidalonAction`: Base action that handles click expenditure.
    - `MakeRunAction`: Runner-specific action.
    - `AdvanceAction`: Corp-specific action.

# Implementation Steps
1. **Setup Directory and ASMDEF**:
    - Create `Assets/CardBattleSystem/_Scripts/BattleCardGameFramework/demos/aidalon/implementation/`.
    - Create `aidalonDemo.asmdef` referencing `csbcgf`.
    - Role: developer | Dependencies: None | Parallelizable: No

2. **Define Constants and Keys**:
    - Implement `AidalonStatKeys` (Credits, Clicks, Score, MaxClicks).
    - Implement `AidalonCollectionKeys` (HQ, RD, Archives, Grip, Stack, Heap, Rig).
    - Role: developer | Dependencies: Step 1 | Parallelizable: Yes

3. **Implement Base Game and State**:
    - Create `AidalonGameState` with asymmetrical player support.
    - Create `AidalonGame` to manage turn flow.
    - Role: developer | Dependencies: Step 2 | Parallelizable: No

4. **Implement Player Classes**:
    - Create `AidalonPlayer`, `AidalonCorpPlayer`, and `AidalonRunnerPlayer`.
    - Setup initial stats and collections.
    - Role: developer | Dependencies: Step 3 | Parallelizable: No

5. **Implement Card System**:
    - Create `AidalonCard` base class.
    - Create `AidalonCorpCard` (Agenda, ICE, Asset) and `AidalonRunnerCard` (Program, Event).
    - Role: developer | Dependencies: Step 4 | Parallelizable: Yes

6. **Implement Actions and Reactions**:
    - Implement `SpendClickAction` and integrate with other actions.
    - Implement `DrawAction`, `GainCreditAction`, `PlayCardAction`.
    - Implement `MakeRunAction` (simplified for demo).
    - Implement `StartOfTurnReaction` to reset Clicks.
    - Role: developer | Dependencies: Step 5 | Parallelizable: No

7. **Create Console Demo Program**:
    - Implement `Program.cs` with a `Main` loop similar to the Hearthstone demo.
    - Implement `ConsoleUtil` for Aidalon-specific state printing.
    - Role: developer | Dependencies: Step 6 | Parallelizable: No

# Verification & Testing
- **Unit Tests**:
    - Verify Clicks are reset at the start of the turn.
    - Verify Clicks are spent when performing actions.
    - Verify Corp cannot perform actions without Clicks.
    - Verify Runner can only make a Run when they have a Click.
- **Manual Verification**:
    - Run the console demo and play through a few turns as both Corp and Runner.
    - Verify credit totals and card movements between collections.
