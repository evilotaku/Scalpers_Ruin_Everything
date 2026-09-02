using UnityEngine;
using UnityEngine.UIElements;
using csbcgf;
using System.Linq;
using System.Collections.Generic;
using BattleCardGameFramework;
using Assets._Scripts;

namespace mahjong
{
    [RequireComponent(typeof(UIDocument))]
    public class MahjongGameUI : MonoBehaviour
    {
        [SerializeField] private VisualTreeAsset m_VisualTreeAsset;
        [SerializeField] private StyleSheet m_StyleSheet;
        [SerializeField] private CardBattleManager m_GameManager;

        private VisualElement root;
        
        private Label wallCountLabel;
        private Label activePlayerLabel;
        private Label statusLabel;
        private VisualElement riverContainer;
        private VisualElement handContainer;
        private Button drawButton;

        private void OnEnable()
        {
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();

            if (m_VisualTreeAsset != null)
            {
                m_VisualTreeAsset.CloneTree(root);
            }

            if (m_StyleSheet != null)
            {
                root.styleSheets.Add(m_StyleSheet);
            }

            // Bind elements
            wallCountLabel = root.Q<Label>("wall-count-label");
            activePlayerLabel = root.Q<Label>("active-player-label");
            statusLabel = root.Q<Label>("status-label");
            riverContainer = root.Q<VisualElement>("river-container");
            handContainer = root.Q<VisualElement>("hand-container");
            drawButton = root.Q<Button>("draw-button");

            if (drawButton != null)
            {
                drawButton.clicked += OnDrawClicked;
            }

            if (m_GameManager == null)
            {
                m_GameManager = FindAnyObjectByType<CardBattleManager>();
            }

            if (m_GameManager != null)
            {
                m_GameManager.OnGameStateUpdated += HandleGameStateUpdated;
                if (m_GameManager.m_CurrentState != null)
                {
                    HandleGameStateUpdated(m_GameManager.m_CurrentState);
                }
            }
        }

        private void OnDisable()
        {
            if (drawButton != null)
            {
                drawButton.clicked -= OnDrawClicked;
            }

            if (m_GameManager != null)
            {
                m_GameManager.OnGameStateUpdated -= HandleGameStateUpdated;
            }
        }

        private void HandleGameStateUpdated(BaseGameClientStateDTO baseState)
        {
            var state = baseState.AsMahjongState();
            if (state == null) return;

            UpdateUI(state);
        }

        private void UpdateUI(MahjongUIState state)
        {
            wallCountLabel.text = $"Wall: {state.WallSize}";
            activePlayerLabel.text = $"Active Player: {state.ActivePlayerIndex}";

            // Update River
            riverContainer.Clear();
            
            // Your River
            if (state.YourState?.River != null)
            {
                foreach (var tile in state.YourState.River)
                {
                    var tileLabel = new Label(GetTileString(tile));
                    tileLabel.AddToClassList("river-tile");
                    riverContainer.Add(tileLabel);
                }
            }

            // Opponent Rivers
            if (state.OpponentStates != null)
            {
                foreach (var opponent in state.OpponentStates)
                {
                    if (opponent.River != null)
                    {
                        foreach (var tile in opponent.River)
                        {
                            var tileLabel = new Label(GetTileString(tile));
                            tileLabel.AddToClassList("river-tile");
                            riverContainer.Add(tileLabel);
                        }
                    }
                }
            }

            // Update Hand
            handContainer.Clear();
            if (state.YourState?.Hand != null)
            {
                // Sort hand by suit and then by value for easier play
                var sortedHand = state.YourState.Hand.OrderBy(c => c.Suit).ThenBy(c => c.Value);

                foreach (var tile in sortedHand)
                {
                    var tileBtn = new Button(() => OnDiscardClicked(tile)) { text = GetTileString(tile) };
                    tileBtn.AddToClassList("hand-tile");
                    handContainer.Add(tileBtn);
                }
            }

            // Check for Win (Simple client-side check if possible, otherwise rely on server state flags if added later)
            // For now we'll keep the logic if we can adapt it to DTOs
            if (state.YourState?.Hand != null && IsWinningHand(state.YourState.Hand))
            {
                statusLabel.text = "WIN!";
            }
            else
            {
                statusLabel.text = "";
            }

            // Enable/Disable Draw Button (13 is standard hand size before drawing)
            bool isMyTurn = state.ActivePlayerIndex == 0; // Assuming 0 is local player for now or compare with PlayerId
            drawButton.SetEnabled(isMyTurn && state.YourState?.HandSize == 13 && state.WallSize > 0);
        }

        private bool IsWinningHand(List<MahjongTileUIState> hand)
        {
            // Simplified win check for UI demo
            return false; 
        }

        private string GetTileString(MahjongTileUIState tile)
        {
            int val = tile.Value;
            MahjongSuit suit = (MahjongSuit)tile.Suit;
            switch (suit)
            {
                case MahjongSuit.Dots: return "D" + val;
                case MahjongSuit.Bamboos: return "B" + val;
                case MahjongSuit.Characters: return "C" + val;
                case MahjongSuit.Winds:
                    switch (val)
                    {
                        case 1: return "E";
                        case 2: return "S";
                        case 3: return "W";
                        case 4: return "N";
                    }
                    break;
                case MahjongSuit.Dragons:
                    switch (val)
                    {
                        case 1: return "R";
                        case 2: return "G";
                        case 3: return "Wh";
                    }
                    break;
            }
            return val.ToString();
        }

        private async void OnDrawClicked()
        {
            if (m_GameManager != null)
            {
                await m_GameManager.DrawCardAsync();
            }
        }

        private async void OnDiscardClicked(MahjongTileUIState tile)
        {
            if (m_GameManager != null)
            {
                await m_GameManager.DiscardCardAsync(tile.Id);
            }
        }
}
}
