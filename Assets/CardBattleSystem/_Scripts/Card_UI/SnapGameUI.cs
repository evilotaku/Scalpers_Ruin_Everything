using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using BattleCardGameFramework;
using Assets._Scripts;

[RequireComponent(typeof(UIDocument))]
public class SnapGameUI : MonoBehaviour
{
    [SerializeField] private CardBattleManager m_GameManager;
    private UIDocument _uiDocument;
    private VisualElement _root;

    private VisualElement _playerHand;
    private VisualElement[] _locations = new VisualElement[3];
    private Label _energyLabel;
    private Label _turnLabel;
    private Button _endTurnButton;

    private void OnEnable()
    {
        _uiDocument = GetComponent<UIDocument>();
        _root = _uiDocument.rootVisualElement;

        _playerHand = _root.Q<VisualElement>("PlayerHand");
        for (int i = 0; i < 3; i++)
        {
            _locations[i] = _root.Q<VisualElement>($"Location{i}");
        }

        _energyLabel = _root.Q<Label>("EnergyLabel");
        _turnLabel = _root.Q<Label>("TurnLabel");
        _endTurnButton = _root.Q<Button>("EndTurnButton");

        if (_endTurnButton != null)
        {
            _endTurnButton.clicked += OnEndTurnClicked;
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
        if (_endTurnButton != null)
        {
            _endTurnButton.clicked -= OnEndTurnClicked;
        }

        if (m_GameManager != null)
        {
            m_GameManager.OnGameStateUpdated -= HandleGameStateUpdated;
        }
    }

    private void HandleGameStateUpdated(BaseGameClientStateDTO baseState)
    {
        var state = baseState.AsSnapState();
        if (state == null) return;

        UpdateUI(state);
    }

    private void UpdateUI(SnapUIState state)
    {
        // Update Hand
        _playerHand.Clear();
        if (state.YourState?.Hand != null)
        {
            foreach (var card in state.YourState.Hand)
            {
                _playerHand.Add(CreateCardUI(card));
            }
        }

        // Update Locations
        for (int i = 0; i < 3; i++)
        {
            UpdateLocationUI(state, i);
        }

        if (state.YourState != null)
        {
            _energyLabel.text = $"Energy: {state.YourState.Energy}/{state.YourState.MaxEnergy}";
        }
        _turnLabel.text = $"Turn: {state.CurrentTurn}/6";
    }

    private VisualElement CreateCardUI(SnapCardUIState card)
    {
        var cardElement = new VisualElement();
        cardElement.AddToClassList("card");
        
        var nameLabel = new Label(card.CardType);
        var costLabel = new Label($"C:{card.Cost}");
        var powerLabel = new Label($"P:{card.Power}");
        
        cardElement.Add(nameLabel);
        cardElement.Add(costLabel);
        cardElement.Add(powerLabel);

        cardElement.RegisterCallback<ClickEvent>(evt => OnCardClicked(card));

        return cardElement;
    }

    private void UpdateLocationUI(SnapUIState state, int index)
    {
        var locationElement = _locations[index];
        if (locationElement == null || state.Locations == null || index >= state.Locations.Count) return;

        var locData = state.Locations[index];
        
        var p1Label = locationElement.Q<Label>("P1Power");
        var p2Label = locationElement.Q<Label>("P2Power");
        
        if (p1Label != null) p1Label.text = locData.YourPower.ToString();
        if (p2Label != null) p2Label.text = locData.OpponentPower.ToString();

        // Reveal logic
        bool isRevealed = state.CurrentTurn > index;
        var locationCard = locationElement.Q<VisualElement>("LocationCard");
        var locationLabel = locationElement.Q<Label>("LocationLabel");

        if (locationCard != null)
        {
            if (isRevealed)
            {
                locationCard.AddToClassList("location-card-front");
                locationCard.RemoveFromClassList("location-card-back");
            }
            else
            {
                locationCard.AddToClassList("location-card-back");
                locationCard.RemoveFromClassList("location-card-front");
            }
        }

        if (locationLabel != null)
        {
            locationLabel.text = locData.Name;
            locationLabel.style.display = isRevealed ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Update Board Cards
        if (state.YourState?.Boards != null && index < state.YourState.Boards.Count)
        {
            UpdateBoardUI(locationElement.Q<VisualElement>("P1Board"), state.YourState.Boards[index]);
        }

        if (state.OpponentState?.Boards != null && index < state.OpponentState.Boards.Count)
        {
            UpdateBoardUI(locationElement.Q<VisualElement>("P2Board"), state.OpponentState.Boards[index]);
        }
    }

    private void UpdateBoardUI(VisualElement boardElement, List<SnapCardUIState> cards)
    {
        if (boardElement == null) return;
        boardElement.Clear();

        // Add 4 placeholders
        VisualElement[] placeholders = new VisualElement[4];
        for (int i = 0; i < 4; i++)
        {
            placeholders[i] = new VisualElement();
            placeholders[i].AddToClassList("card-placeholder");
            boardElement.Add(placeholders[i]);
        }
        
        if (cards == null) return;

        // Mapping: 0->0 (TL), 1->1 (TR), 2->3 (BR), 3->2 (BL)
        int[] mapping = { 0, 1, 3, 2 };

        for (int i = 0; i < cards.Count && i < 4; i++)
        {
            var card = cards[i];
            var cardUI = CreateCardUI(card);
            placeholders[mapping[i]].Add(cardUI);
        }
    }

    private async void OnCardClicked(SnapCardUIState card)
    {
        // Simple logic: Play to middle location for now (index 1)
        if (m_GameManager != null)
        {
            await m_GameManager.PlayCardAsync(card.Id, "1");
        }
    }

    private async void OnEndTurnClicked()
    {
        if (m_GameManager != null)
        {
            await m_GameManager.EndTurnAsync();
        }
    }
}