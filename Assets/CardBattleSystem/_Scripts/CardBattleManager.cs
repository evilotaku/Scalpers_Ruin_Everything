using BattleCardGameFramework;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.CloudCode;
using Unity.Services.CloudCode.Subscriptions;
using Unity.Services.Multiplayer;
using UnityEngine;


namespace Assets._Scripts
{
    public class CardBattleManager : MonoBehaviour
    {
        public enum ModuleType { Hearthstone, Snap, Mahjong, Hubworld, Dungeon }

        [Header("Module Configuration")]
        public ModuleType activeModule = ModuleType.Hearthstone;

        ISession session;  
        public string SessionId;

        public IBattleGameClient m_Client;

        public BaseGameClientStateDTO m_CurrentState;

        public event Action<BaseGameClientStateDTO> OnGameStateUpdated;
        public event Action<string> OnErrorOccurred;

        private void Awake()
        {
           OnGameStateUpdated += (state) => Debug.Log($"Game state updated. {JsonConvert.SerializeObject(state)}");
        }

        public void InitializeClient(string sessionId)
        {
            SessionId = sessionId;
            switch (activeModule)
            {
                case ModuleType.Snap:
                    m_Client = new SnapCloudModuleClient(SessionId);
                    break;
                case ModuleType.Mahjong:
                    m_Client = new MahjongCloudModuleClient(SessionId);
                    break;
                case ModuleType.Hearthstone:                
                    m_Client = new HearthstoneCloudModuleClient(SessionId);
                    break;
                case ModuleType.Hubworld:
                    m_Client = new HubworldCloudModuleClient(SessionId);
                    break;
            }
        }

        public void OnInitialized()
        {                       
            var _ = SubscribeToPlayerMessages();
            MultiplayerService.Instance.SessionAdded += (session) =>
            {               
                print("Session added: " + session.Id);
                SessionId = session.Id;
                this.session = session;
                this.session.PlayerJoined += async (player) =>
                {
                    print("Player joined: " + session.Players.First(p => p.Id == player).GetPlayerName());
                    if (session.IsHost) await StartGameAsync();
                };

                PlayerPrefs.SetString("SessionId", SessionId);
            };

            if(PlayerPrefs.GetString("SessionId", "") != "")
            {
                ReconnectGame(PlayerPrefs.GetString("SessionId"));
            };
        }

        /// <summary>
        /// Start a new game with an opponent.
        /// </summary>
        [ContextMenu("Start Game")]
        public async Task StartGameAsync()
        {
            var opponentPlayer = session.Players.FirstOrDefault(p => p.Id != AuthenticationService.Instance.PlayerId);
            Debug.Log($"Attempting to create game session {SessionId} with opponent {opponentPlayer.GetPlayerName()}...");
            var p1Deck = session.Players.FirstOrDefault(p => p.Id == AuthenticationService.Instance.PlayerId).Properties["DeckName"].Value;
            var p2Deck = opponentPlayer.Properties["DeckName"].Value;
            
            InitializeClient(SessionId);

            try
            {
                switch (m_Client)
                {
                    case HearthstoneCloudModuleClient hsClient:
                        {
                            string json = await hsClient.CreateGame(default, opponentPlayer.Id, p1Deck, p2Deck); 

                            m_CurrentState = JsonConvert.DeserializeObject<HearthstoneUIState>(json);
                            break;
                        }

                    case MahjongCloudModuleClient mahjongClient:
                        {
                            var opponentIds = session.Players.Where(p => p.Id != AuthenticationService.Instance.PlayerId).Select(p => p.Id).ToList();
                            // Ensure we have 3 opponents for Mahjong
                            string p2 = opponentIds.Count > 0 ? opponentIds[0] : "";
                            string p3 = opponentIds.Count > 1 ? opponentIds[1] : "";
                            string p4 = opponentIds.Count > 2 ? opponentIds[2] : "";

                            string json = await mahjongClient.CreateGame(default, p2, p3, p4);
                            m_CurrentState = JsonConvert.DeserializeObject<MahjongUIState>(json);
                            break;
                        }

                    case SnapCloudModuleClient snapClient:
                        {                          
                            string json = await snapClient.CreateGame(default, opponentPlayer.Id);
                            m_CurrentState = JsonConvert.DeserializeObject<SnapUIState>(json);
                            break;
                        }

                    case HubworldCloudModuleClient hubworldClient:
                        {
                            string json = await hubworldClient.CreateGame(default, opponentPlayer.Id, p1Deck, p2Deck);
                            m_CurrentState = JsonConvert.DeserializeObject<HubworldUIState>(json);
                            break;
                        }

                    default:
                        m_CurrentState = await m_Client.GetPlayerState();
                        break;
                }

                print("Game created successfully!");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to create game: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
                return;
            }
            OnGameStateUpdated?.Invoke(m_CurrentState);
        }

        public void ReconnectGame(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return;
            InitializeClient(sessionId);
            _ = RefreshStateAsync();
        }

        /// <summary>
        /// Query the current game state from the cloud.
        /// </summary>
        public async Task RefreshStateAsync()
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.GetPlayerState();

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to fetch state: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// Play a card from hand to board, optionally targeting another card or player.
        /// </summary>
        public async Task PlayCardAsync(int cardId, string targetId = "")
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.PlayCard(cardId, targetId);

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to play card: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        public async Task DrawCardAsync()
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.DrawCard();

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to draw card: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        public async Task DiscardCardAsync(int cardId)
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.DiscardCard(cardId);

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to discard card: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// Attack a target on the board or opponent player using an active monster.
        /// </summary>
        public async Task AttackAsync(int attackerCardId, string targetId)
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.Attack(attackerCardId, targetId);

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Attack action failed: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        /// <summary>
        /// End the current player's turn.
        /// </summary>
        public async Task EndTurnAsync()
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                m_CurrentState = await m_Client.EndTurn();

                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to end turn: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        public async Task GainShardAsync()
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                if (m_Client is HubworldCloudModuleClient hubworldClient)
                {
                    m_CurrentState = await hubworldClient.GainShard();
                    OnGameStateUpdated?.Invoke(m_CurrentState);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to gain shard: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        public async Task DelveAsync(int pathIndex)
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                if (m_Client is HubworldCloudModuleClient hubworldClient)
                {
                    m_CurrentState = await hubworldClient.Delve(pathIndex);
                    OnGameStateUpdated?.Invoke(m_CurrentState);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to delve: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        public async Task CollectAsync(int cardId, int collectType)
        {
            if (string.IsNullOrEmpty(SessionId) || m_Client == null) return;

            try
            {
                if (m_Client is HubworldCloudModuleClient hubworldClient)
                {
                    m_CurrentState = await hubworldClient.Collect(cardId, collectType);
                    OnGameStateUpdated?.Invoke(m_CurrentState);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to collect: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        SubscriptionEventCallbacks callbacks = new();
        public async Task SubscribeToPlayerMessages()
        {
            callbacks.ConnectionStateChanged += (state) => print($"[Cloud Code Event] Connection state changed: {state}");            
            callbacks.Kicked += () => print($"Player was kicked from session");
            callbacks.Error += (error) => print($"Error in subscription events: {error}");
            callbacks.MessageReceived += PlayerMessageRecieved;
            try
            {
                await CloudCodeService.Instance.SubscribeToPlayerMessagesAsync(callbacks);
            }
            catch (CloudCodeException e)
            {
                Debug.LogError($"Failed to subscribe to player messages: {e.Message}");
                OnErrorOccurred?.Invoke(e.Message);
            }
        }

        void PlayerMessageRecieved(IMessageReceivedEvent evt)
        {
            var dtoType = GetCurrentDTOType();
            var state = JsonConvert.DeserializeObject(evt.Message, dtoType) as BaseGameClientStateDTO;
            if (state != null)
            {
                m_CurrentState = state;
                OnGameStateUpdated?.Invoke(m_CurrentState);
            }
        }

        private Type GetCurrentDTOType()
        {
            switch (activeModule)
            {
                case ModuleType.Snap:
                    return typeof(SnapUIState);
                case ModuleType.Mahjong:
                    return typeof(MahjongUIState);
                case ModuleType.Hubworld:
                    return typeof(HubworldUIState);
                case ModuleType.Hearthstone:
                default:
                    return typeof(HearthstoneUIState);
            }
        }

        private void OnDestroy()
        {
            callbacks.MessageReceived -= PlayerMessageRecieved;  
        }
    }
}

