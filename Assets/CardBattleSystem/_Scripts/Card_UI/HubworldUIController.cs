using Assets._Scripts;
using BattleCardGameFramework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace hubworld
{
    [RequireComponent(typeof(UIDocument))]
    public class HubworldUIController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CardBattleManager gameManager;

        private VisualElement _root;
        
        // Areas
        private VisualElement _rivalGrid;
        private VisualElement _localGrid;
        private ScrollView _council;

        // Stats
        private Label _localActions;
        private Label _localShards;
        private Label _localHeat;
        private Label _localScore;

        private Label _rivalActions;
        private Label _rivalShards;
        private Label _rivalHeat;
        private Label _rivalScore;

        // Counters
        private Label _network;
        private Label _archives;
        private Label _scrap;
        private Label _securedAgents;
        private Label _turnLabel;

        // Selection
        private int _selectedCardId = -1;

        // Buttons
        private Button _gainShardBtn;
        private Button _drawBtn;
        private Button _endTurnBtn;

        private void OnEnable()
        {
            _root = GetComponent<UIDocument>().rootVisualElement;

            // Query Elements
            _rivalGrid = _root.Q<VisualElement>("rival-grid");
            _localGrid = _root.Q<VisualElement>("local-grid");
            _council = _root.Q<ScrollView>("council");

            _localActions = _root.Q<Label>("local-actions");
            _localShards = _root.Q<Label>("local-shards");
            _localHeat = _root.Q<Label>("local-heat");
            _localScore = _root.Q<Label>("local-score");

            _rivalActions = _root.Q<Label>("rival-actions");
            _rivalShards = _root.Q<Label>("rival-shards");
            _rivalHeat = _root.Q<Label>("rival-heat");
            _rivalScore = _root.Q<Label>("rival-score");

            _network = _root.Q<Label>("network");
            _archives = _root.Q<Label>("archives");
            _scrap = _root.Q<Label>("scrap");
            _securedAgents = _root.Q<Label>("score-label");
            _turnLabel = _root.Q<Label>("turn-label");

            _gainShardBtn = _root.Q<Button>("gain-shard-btn");
            _drawBtn = _root.Q<Button>("draw-btn");
            _endTurnBtn = _root.Q<Button>("end-turn-btn");

            // Register Callbacks
            if (_gainShardBtn != null) _gainShardBtn.clicked += OnGainShardClicked;
            if (_drawBtn != null) _drawBtn.clicked += OnDrawClicked;
            if (_endTurnBtn != null) _endTurnBtn.clicked += OnEndTurnClicked;

            RegisterSlotCallbacks(_localGrid, true);
            RegisterSlotCallbacks(_rivalGrid, false);

            if (gameManager == null) gameManager = FindAnyObjectByType<CardBattleManager>();
            if (gameManager != null) gameManager.OnGameStateUpdated += HandleGameStateUpdated;
        }

        private void OnDisable()
        {
            if (_gainShardBtn != null) _gainShardBtn.clicked -= OnGainShardClicked;
            if (_drawBtn != null) _drawBtn.clicked -= OnDrawClicked;
            if (_endTurnBtn != null) _endTurnBtn.clicked -= OnEndTurnClicked;
            
            if (gameManager != null) gameManager.OnGameStateUpdated -= HandleGameStateUpdated;
        }

        private void HandleGameStateUpdated(BaseGameClientStateDTO baseState)
        {
            var state = baseState.AsHubworldState();
            if (state != null) UpdateUI(state);
        }

        private void RegisterSlotCallbacks(VisualElement grid, bool isLocal)
        {
            if (grid == null) return;
            var slots = grid.Query<VisualElement>(className: "grid-slot").ToList();
            for (int i = 0; i < slots.Count; i++)
            {
                int index = i;
                slots[i].RegisterCallback<ClickEvent>(evt => OnSlotClicked(isLocal, index));
            }
        }

        private void OnSlotClicked(bool isLocal, int index)
        {
            if (isLocal && _selectedCardId != -1)
            {
                string[] gridKeys = {
                    HubworldCollectionKeys.Grid_0_0, HubworldCollectionKeys.Grid_0_1, HubworldCollectionKeys.Grid_0_2,
                    HubworldCollectionKeys.Grid_1_0, HubworldCollectionKeys.Grid_1_1, HubworldCollectionKeys.Grid_1_2,
                    HubworldCollectionKeys.Grid_2_0, HubworldCollectionKeys.Grid_2_1, HubworldCollectionKeys.Grid_2_2
                };

                string gridKey = gridKeys[index];
                _ = gameManager?.PlayCardAsync(_selectedCardId, gridKey);
                _selectedCardId = -1;
            }
            else if (!isLocal && _selectedCardId == -1)
            {
                // Delve logic: index % 3 gives the column (path)
                int pathIndex = index % 3;
                _ = gameManager?.DelveAsync(pathIndex);
            }
        }

        public void UpdateUI(HubworldUIState state)
        {
            // Update Stats
            UpdateStats(state.YourState, _localActions, _localShards, _localHeat, _localScore);
            UpdateStats(state.OpponentState, _rivalActions, _rivalShards, _rivalHeat, _rivalScore);

            // Update Counters
            if (_network != null) _network.text = $"Network: {state.YourState.NetworkSize}";
            if (_archives != null) _archives.text = $"Archives: {state.YourState.ArchivesSize}";
            if (_scrap != null) _scrap.text = $"Scrap: {state.YourState.ScrapSize}";
            if (_securedAgents != null) _securedAgents.text = $"Secured Agents: {state.YourState.Score}";

            // Update Grids
            UpdateGrid(_localGrid, state.YourState.Grid);
            UpdateGrid(_rivalGrid, state.OpponentState.Grid);

            // Update Turn Info
            if (_turnLabel != null)
            {
                bool isYourTurn = state.ActivePlayerId == gameManager.SessionId; // Or check ActivePlayerIndex
                // Note: CardBattleManager usually exposes local player ID or we can check index
                // For simplicity in this demo, we'll use a placeholder or check ID
                
                if (state.ActivePlayerId == Unity.Services.Authentication.AuthenticationService.Instance.PlayerId)
                {
                    _turnLabel.text = "YOUR TURN";
                    _turnLabel.RemoveFromClassList("turn-indicator--rival");
                    _turnLabel.AddToClassList("turn-indicator--local");
                }
                else
                {
                    _turnLabel.text = "RIVAL TURN";
                    _turnLabel.RemoveFromClassList("turn-indicator--local");
                    _turnLabel.AddToClassList("turn-indicator--rival");
                }
            }

            // Update Hand
            UpdateCouncil(state.YourState.Council);
        }

        private void UpdateStats(HubworldPlayerUIState player, Label actions, Label shards, Label heat, Label score)
        {
            if (actions != null) actions.text = player.Actions.ToString();
            if (shards != null) shards.text = player.Shards.ToString();
            if (heat != null) heat.text = player.Heat.ToString();
            if (score != null) score.text = player.Score.ToString();
        }

        private void UpdateGrid(VisualElement gridContainer, List<HubworldCardUIState> cards)
        {
            if (gridContainer == null || cards == null) return;
            var slots = gridContainer.Query<VisualElement>(className: "grid-slot").ToList();
            
            for (int i = 0; i < slots.Count && i < cards.Count; i++)
            {
                var slot = slots[i];
                slot.Clear();
                if (cards[i] != null)
                {
                    slot.Add(CreateCardUI(cards[i]));
                }
            }
        }

        private void UpdateCouncil(List<HubworldCardUIState> cards)
        {
            if (_council == null || cards == null) return;
            _council.Clear();
            foreach (var card in cards)
            {
                _council.Add(CreateCardUI(card, true));
            }
        }

        private VisualElement CreateCardUI(HubworldCardUIState dto, bool isCouncilCard = false)
        {
            var cardUI = new VisualElement();
            cardUI.AddToClassList("card");
            cardUI.AddToClassList(dto.IsForged ? "forged" : "unforged");
            if (dto.IsExhausted) cardUI.AddToClassList("exhausted");

            if (dto.Id == _selectedCardId)
            {
                cardUI.AddToClassList("selected");
            }

            var label = new Label(dto.CardType);
            cardUI.Add(label);

            if (isCouncilCard)
            {
                cardUI.RegisterCallback<ClickEvent>(evt =>
                {
                    _selectedCardId = dto.Id;
                    // Trigger redraw to show selection highlight
                    if (gameManager?.m_CurrentState is HubworldUIState state) UpdateUI(state);
                });
            }

            return cardUI;
        }

        // Action Callbacks
        private void OnGainShardClicked() => _ = gameManager?.GainShardAsync();
        private void OnDrawClicked() => _ = gameManager?.DrawCardAsync();
        private void OnEndTurnClicked() => _ = gameManager?.EndTurnAsync();
    }
}
