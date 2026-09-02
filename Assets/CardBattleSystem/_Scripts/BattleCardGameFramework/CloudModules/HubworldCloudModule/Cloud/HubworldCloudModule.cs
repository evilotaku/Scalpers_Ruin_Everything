using BattleCardGameFramework;
using csbcgf;
using hubworld;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Services.CloudCode.Apis;
using Unity.Services.CloudCode.Apis.Extensions;
using Unity.Services.CloudCode.Core;
using Unity.Services.CloudSave.Api;
using Unity.Services.CloudSave.Model;

[StateScope(Scope.MultiplayerSession)]
public class HubworldCloudModule
{
    private readonly IPushClient m_PushClient;
    private readonly ILogger<HubworldCloudModule> _logger;
    private readonly ITimerService _timerService;
    private readonly IGameApiClient _gameApiClient;

    public HubworldCloudModule(IPushClient pushClient, ILogger<HubworldCloudModule> logger, ITimerService timerService, IGameApiClient gameApiClient)
    {
        m_PushClient = pushClient;
        _logger = logger;
        _timerService = timerService;
        _gameApiClient = gameApiClient;
    }

    public string GameState;
    public string activeTurnTimer;
    public float turnTimeLimit = 90f; // seconds

    private void InitializeDeck(HubworldPlayer player)
    {
        ICardCollection network = player.GetCardCollection(HubworldCollectionKeys.Network);
        for (int i = 0; i < 5; i++)
        {
            network.Add(new AgentCard(2, 0, 1));
            network.Add(new ObstacleCard(1, 1, 2));
            network.Add(new SourceCard(0, 2, 0));
        }
    }

    [CloudCodeFunction("CreateGame")]
    public async Task<string> CreateGame(IExecutionContext context, string player2Id, string player1DeckName = "Default", string player2DeckName = "Default")
    {
        HubworldGameState gameState = new HubworldGameState();

        // Set up Player 1
        MultiplayerHubworldPlayer player1 = new MultiplayerHubworldPlayer(context.PlayerId);
        InitializeDeck(player1);
        gameState.AddPlayer(player1);

        // Set up Player 2
        MultiplayerHubworldPlayer player2 = new MultiplayerHubworldPlayer(player2Id);
        InitializeDeck(player2);
        gameState.AddPlayer(player2);

        // Assign unique card IDs
        int nextCardId = 1;
        foreach (ICard card in gameState.Cards)
        {
            if (card is Card concreteCard)
            {
                concreteCard.Id = nextCardId++;
            }
        }

        // Create Game
        HubworldGame game = new HubworldGame(gameState);

        // Shuffling decks
        foreach (var player in game.State.Players)
        {
            player.GetCardCollection(HubworldCollectionKeys.Network).Shuffle();
        }

        // Draw starting hands (5 cards each)
        foreach (HubworldPlayer player in game.State.Players)
        {
            for (int i = 0; i < 5; i++)
            {
                ICardCollection network = player.GetCardCollection(HubworldCollectionKeys.Network);
                ICardCollection council = player.GetCardCollection(HubworldCollectionKeys.Council);
                if (!network.IsEmpty)
                {
                    ICard card = network.First;
                    game.ExecuteSequentially(new List<IAction>
                    {
                        new RemoveCardFromCardCollectionAction(network, card),
                        new AddCardToCardCollectionAction(council, card)
                    });
                }
            }
        }

        // Set active player to player 1 initially
        gameState.ActivePlayerIndex = 0;

        activeTurnTimer = await _timerService.RegisterTimerAsync(TimeSpan.FromSeconds(turnTimeLimit), "EndTurn");

        GameState = JsonSerializer.ToJson(game);
        
        try
        {
            var message = JsonSerializer.ToJson(MaskStateForPlayer(game, player2Id));
            await m_PushClient.SendPlayerMessageAsync(context, message: message, playerId: player2Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to Player: {PlayerId}", player2Id);
        }

        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    [CloudCodeFunction("GetPlayerState")]
    public string GetPlayerState(IExecutionContext ctx)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState); 
        return JsonSerializer.ToJson(MaskStateForPlayer(game, ctx.PlayerId));
    }

    [CloudCodeFunction("GainShard")]
    public async Task<string> GainShard(IExecutionContext context)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState);
        MultiplayerHubworldPlayer activePlayer = (MultiplayerHubworldPlayer)game.State.ActivePlayer;
        
        if (activePlayer.PlayerId != context.PlayerId)
        {
            throw new Exception("It is not your turn!");
        }

        if(activePlayer.GetValue(HubworldStatKeys.Actions) <= 0)
        {
            throw new Exception("You are out of Actions!");
        }
        game.Execute(new GainShardAction());

        GameState = JsonSerializer.ToJson(game);
        foreach (MultiplayerHubworldPlayer player in game.State.Players.Cast<MultiplayerHubworldPlayer>())
        {
            if (player.PlayerId != context.PlayerId)
            {
                await m_PushClient.SendPlayerMessageAsync(context, JsonSerializer.ToJson(MaskStateForPlayer(game, player.PlayerId)), playerId: player.PlayerId);
            }
        }
        
        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    [CloudCodeFunction("DrawCard")]
    public async Task<string> DrawCard(IExecutionContext context)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState);
        MultiplayerHubworldPlayer activePlayer = (MultiplayerHubworldPlayer)game.State.ActivePlayer;
        
        if (activePlayer.PlayerId != context.PlayerId)
        {
            throw new Exception("It is not your turn!");
        }

        game.Execute(new DrawAction());

        GameState = JsonSerializer.ToJson(game);
        foreach (MultiplayerHubworldPlayer player in game.State.Players.Cast<MultiplayerHubworldPlayer>())
        {
            if (player.PlayerId != context.PlayerId)
            {
                await m_PushClient.SendPlayerMessageAsync(context, JsonSerializer.ToJson(MaskStateForPlayer(game, player.PlayerId)), playerId: player.PlayerId);
            }
        }
        
        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    [CloudCodeFunction("StageCard")]
    public async Task<string> StageCard(IExecutionContext context, int cardId, string gridSlotKey)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState);
        MultiplayerHubworldPlayer activePlayer = (MultiplayerHubworldPlayer)game.State.ActivePlayer;
        
        if (activePlayer.PlayerId != context.PlayerId)
        {
            throw new Exception("It is not your turn!");
        }

        ICardCollection council = activePlayer.GetCardCollection(HubworldCollectionKeys.Council);
        ICard cardToStage = council.Cards.FirstOrDefault(c => c is Card concrete && concrete.Id == cardId);

        if (cardToStage == null)
        {
            throw new Exception("Card not found in council.");
        }

        game.Execute(new StageAction(cardToStage, gridSlotKey));

        GameState = JsonSerializer.ToJson(game);
        foreach (MultiplayerHubworldPlayer player in game.State.Players.Cast<MultiplayerHubworldPlayer>())
        {
            if (player.PlayerId != context.PlayerId)
            {
                await m_PushClient.SendPlayerMessageAsync(context, JsonSerializer.ToJson(MaskStateForPlayer(game, player.PlayerId)), playerId: player.PlayerId);
            }
        }
        
        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    [CloudCodeFunction("Delve")]
    public async Task<string> Delve(IExecutionContext context, int pathIndex)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState);
        MultiplayerHubworldPlayer activePlayer = (MultiplayerHubworldPlayer)game.State.ActivePlayer;
        
        if (activePlayer.PlayerId != context.PlayerId)
        {
            throw new Exception("It is not your turn!");
        }

        game.Execute(new DelveAction(pathIndex));

        GameState = JsonSerializer.ToJson(game);
        foreach (MultiplayerHubworldPlayer player in game.State.Players.Cast<MultiplayerHubworldPlayer>())
        {
            if (player.PlayerId != context.PlayerId)
            {
                await m_PushClient.SendPlayerMessageAsync(context, JsonSerializer.ToJson(MaskStateForPlayer(game, player.PlayerId)), playerId: player.PlayerId);
            }
        }
        
        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    [CloudCodeFunction("EndTurn")]
    public async Task<string> EndTurn(IExecutionContext context)
    {
        HubworldGame game = JsonSerializer.FromJson<HubworldGame>(GameState);
        MultiplayerHubworldPlayer activePlayer = (MultiplayerHubworldPlayer)game.State.ActivePlayer;

        if (activePlayer.PlayerId != context.PlayerId)
        {
            throw new Exception("It is not your turn!");
        }

        var timerId = await _timerService.GetTimerAsync(activeTurnTimer);
        timerId?.Cancel();
        game.Execute(new EndAction());
        activeTurnTimer = await _timerService.RegisterTimerAsync(TimeSpan.FromSeconds(turnTimeLimit), "EndTurn");

        GameState = JsonSerializer.ToJson(game);
        foreach (MultiplayerHubworldPlayer player in game.State.Players.Cast<MultiplayerHubworldPlayer>())
        {
            if (player.PlayerId != context.PlayerId)
            {
                await m_PushClient.SendPlayerMessageAsync(context, JsonSerializer.ToJson(MaskStateForPlayer(game, player.PlayerId)), playerId: player.PlayerId);
            }
        }
        
        return JsonSerializer.ToJson(MaskStateForPlayer(game, context.PlayerId));
    }

    private HubworldUIState MaskStateForPlayer(HubworldGame game, string callerPlayerId)
    {
        MultiplayerHubworldPlayer player1 = (MultiplayerHubworldPlayer)game.State.Players.ElementAt(0);
        MultiplayerHubworldPlayer player2 = (MultiplayerHubworldPlayer)game.State.Players.ElementAt(1);

        MultiplayerHubworldPlayer caller = player1.PlayerId == callerPlayerId ? player1 : player2;
        MultiplayerHubworldPlayer opponent = player1.PlayerId == callerPlayerId ? player2 : player1;

        return new HubworldUIState
        {
            IsGameOver = game.IsGameOver,
            ActivePlayerIndex = game.State.ActivePlayerIndex,
            YourState = MapPlayerState(caller, false),
            OpponentState = MapPlayerState(opponent, true)
        };
    }

    private HubworldPlayerUIState MapPlayerState(HubworldPlayer player, bool maskCouncil)
    {
        return new HubworldPlayerUIState
        {
            PlayerId = (player as MultiplayerHubworldPlayer)?.PlayerId ?? "",
            Actions = player.GetValue(HubworldStatKeys.Actions),
            Shards = player.GetValue(HubworldStatKeys.Shards),
            Heat = player.GetValue(HubworldStatKeys.Heat),
            Score = player.GetValue(HubworldStatKeys.Score),
            NetworkSize = player.GetCardCollection(HubworldCollectionKeys.Network).Size,
            ArchivesSize = player.GetCardCollection(HubworldCollectionKeys.Archives).Size,
            ScrapSize = player.GetCardCollection(HubworldCollectionKeys.Scrap).Size,
            Council = maskCouncil
                ? player.GetCardCollection(HubworldCollectionKeys.Council).Cards.Select(_ => new HubworldCardUIState { Id = 0, CardType = "Hidden" }).ToList()
                : player.GetCardCollection(HubworldCollectionKeys.Council).Cards.Select(c => MapCard(c)).ToList(),
            Grid = new List<HubworldCardUIState>
            {
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_0_0).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_0_1).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_0_2).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_1_0).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_1_1).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_1_2).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_2_0).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_2_1).First),
                MapCard(player.GetCardCollection(HubworldCollectionKeys.Grid_2_2).First)
            }
        };
    }

    private HubworldCardUIState MapCard(ICard card)
    {
        if (card == null) return null;
        Card concrete = (Card)card;
        HubworldCard hc = card as HubworldCard;
        return new HubworldCardUIState
        {
            Id = concrete.Id,
            CardType = card.GetType().Name,
            ShardCost = card.GetValue(HubworldStatKeys.ShardCost),
            ScrapCost = card.GetValue(HubworldStatKeys.ScrapCost),
            Barrier = card.GetValue(HubworldStatKeys.Barrier),
            IsForged = hc?.IsForged ?? false,
            IsExhausted = hc?.IsExhausted ?? false
        };
    }
}

public class ModuleConfig : ICloudCodeSetup
{
    public void Setup(ICloudCodeConfig config)
    {
        config.AddGameApiClient();
    }
}
