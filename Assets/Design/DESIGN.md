# Game Design: Hubworld Aidalon UI

This document specifies the visual identity, UI structure, and game feedback for the Hubworld Aidalon demo.

## UI Design

- **Color system:**
  - **Base:** Deep Charcoal (`#0F111A`) for root background.
  - **Surface:** Semi-transparent Black (`rgba(0, 0, 0, 0.7)`) for panels.
  - **Player Primary:** Neon Cyan (`#00F0FF`) for local stats and highlights.
  - **Rival Primary:** Neon Magenta (`#FF00FF`) for rival stats and warning elements.
  - **Accent:** Electric Yellow (`#FFF000`) for high-priority action buttons.
  - **Interactive:** White (`#FFFFFF`) with 0.8 opacity for standard text and icons.
- **Typography:**
  - **Headers:** Bold Sans-Serif (e.g., Inter Bold), uppercase, 24px.
  - **Stats:** Monospaced (e.g., Roboto Mono), 20px, high contrast.
  - **Body:** Modern Sans-Serif, 14px-16px.
- **Layout:**
  - **Root:** Full-screen vertical flex layout.
  - **Rival Area (Top):**
    - Stats Row: Horizontal flex, center-aligned. Icons for ⚡ (Actions), ◇ (Shards), 🔥 (Heat), and Score.
    - Rival Grid: 3x3 square grid centered below stats.
  - **Central Area (Mid):**
    - Districts: Horizontal container for "Network" (Deck), "Archives" (Discard), and "Scrap" (Exile).
    - Score Area: Secured agents display.
  - **Local Area (Bottom):**
    - Local Grid: 3x3 square grid centered.
    - Council (Hand): Horizontal scrollable list below the grid.
    - Local Stats Row: Mirrored stat layout from Rival area, tinted Neon Cyan.
  - **Action Panel (Side/Bottom):** Persistent buttons for "Gain Shard", "Draw", and "End Turn".
- **Components:**
  - **Grid Slots:** 100x100px squares.
    - *Empty:* Dashed neon border (0.2 opacity).
    - *Occupied:* Solid neon border, card content filled.
  - **Cards:**
    - *Forged (Faceup):* High-detail card art, visible stats (ShardCost, ScrapCost, Barrier).
    - *Unforged (Facedown):* Holographic "Encrypted" pattern, cyan/magenta glitch texture.
    - *Exhausted:* 45-degree rotation, 0.4 grayscale tint.

## Asset Design

- **Visual Identity:** Cyberpunk / High-Tech Glitch. Visuals should feel like a digital overlay on a dark world.
- **Palette:**
  - **Dominant:** Cyan (`#00F0FF`) / Magenta (`#FF00FF`)
  - **Secondary:** Dark Indigo (`#1A1B26`)
  - **Accent:** Yellow (`#FFF000`)
- **Composition Rules:**
  - Use thin (1px-2px) neon borders for all containers.
  - Subtle scanline textures on large surfaces.
  - Glowing drop shadows for active elements (Cyan glow for player, Magenta for rival).

## Game Feedback

- **Genre profile:** High-Energy Tactical.
- **Interaction map:**

| Interaction | Tier | Importance | Camera | Time | Transform | Visual | Audio | Rationale |
|------------|------|-----------|--------|------|-----------|--------|-------|-----------|
| Play Card | core | Medium | — | — | Pop (1.2x) | Trail effect to slot | Digital Zip | Confirms movement |
| Gain Shard | core | Light | — | — | Pulse (1.1x) | Floating text "+1" | Synth Ping | Acknowledges resource |
| Breach | optional | Heavy | Shake (2px) | Hitstop (0.05s) | Shake slot | Glitch flash | Distortion | Impactful grid change |
| End Turn | core | Medium | — | — | — | Screen Wipe (Cyan) | Data sweep | Clear phase transition |

- **Assets needed:**
  - **(core) Card Base:** Standard rectangular frame, Cyberpunk theme.
  - **(core) Grid Slot:** 1x1 frame, dashed/solid states.
  - **(optional) Stat Icons:** ⚡, ◇, 🔥, Score (Trophy/Data).
  - **(core) Card Back:** Unforged state texture.

## Implementation Guidelines (for Developer)

### UXML Structure
- **VisualElement** `root` (class: `hubworld-root`)
  - **VisualElement** `rival-area` (class: `area-top`)
    - **VisualElement** `rival-stats` (class: `stats-row rival-stats`)
      - Icons and Labels for Actions (⚡), Shards (◇), Heat (🔥), Score.
    - **VisualElement** `rival-grid` (class: `grid-3x3`)
      - 9x **VisualElement** (class: `grid-slot`)
  - **VisualElement** `central-area` (class: `area-mid`)
    - **VisualElement** `districts` (class: `districts-row`)
      - `network`, `archives`, `scrap` counters.
    - **VisualElement** `score-area` (class: `score-display`)
  - **VisualElement** `local-area` (class: `area-bottom`)
    - **VisualElement** `local-grid` (class: `grid-3x3`)
      - 9x **VisualElement** (class: `grid-slot`)
    - **ScrollView** `council` (class: `hand-row`)
    - **VisualElement** `local-stats` (class: `stats-row local-stats`)
  - **VisualElement** `action-panel` (class: `action-panel`)
    - **Button** `gain-shard-btn`, `draw-btn`, `end-turn-btn`.

### USS Requirements
- Use Flexbox for layout.
- `grid-3x3`: `flex-wrap: wrap`, `width: 320px` (3x100px slots + margins).
- `grid-slot`: `width: 100px`, `height: 100px`, neon border styles.
- `area-top` and `area-bottom` should take proportional vertical space.
- `area-mid` should be a slim divider.
- Apply neon cyan tinting to `local-stats` and neon magenta to `rival-stats`.
- Cards should support an `.exhausted` class that applies rotation and grayscale.

