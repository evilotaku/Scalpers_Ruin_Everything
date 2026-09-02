using Assets._Scripts;
using mahjong;
using System;
using Unity.Netcode;
using Unity.Services.Multiplayer.Components;
using UnityEngine;

public enum GameState { Lobby, Playing }

/// <summary>
/// Owns game phase state (Lobby/Playing) for all clients via NetworkVariable.
/// </summary>
public class GameManager : NetworkBehaviour
{
    public static GameManager Instance { get; private set; }

    // C# event — safe to subscribe before the network starts (LobbyController, FPSController).
    public static event Action OnGameStarted;

    private CardBattleManager cardBattleManager;
    private PlayerSpawnManager playerSpawnManager;

    public NetworkVariable<GameState> CurrentState = new NetworkVariable<GameState>(
        GameState.Lobby,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public MultiplayerSession Lobby;

    private void Awake()
    {
        Instance = this;
        cardBattleManager = GetComponent<CardBattleManager>();
        playerSpawnManager = GetComponent<PlayerSpawnManager>();
    }

    public override void OnNetworkSpawn()
    {
        CurrentState.OnValueChanged += (_, next) =>
        {
            if (next == GameState.Playing) OnGameStarted?.Invoke();
        };

        // Already Playing when this spawns (shouldn't happen, but guard anyway).
        if (CurrentState.Value == GameState.Playing) OnGameStarted?.Invoke();
    }

    [Rpc(SendTo.Server)]
    public void StartGameRpc()
    {
        if (!IsServer) return;
        CurrentState.Value = GameState.Playing;
        switch (cardBattleManager.activeModule)
        {
            case CardBattleManager.ModuleType.Hearthstone:
                FindAnyObjectByType<HearthstoneUI>().enabled = true;
                break;
            case CardBattleManager.ModuleType.Snap:
                FindAnyObjectByType<SnapGameUI>().enabled = true;
                break;
            case CardBattleManager.ModuleType.Mahjong:
                FindAnyObjectByType<MahjongGameUI>().enabled = true;
                break;
            case CardBattleManager.ModuleType.Dungeon:
                playerSpawnManager.StartDungeon();
                break;

        }
    }
}
