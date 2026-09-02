using System.Threading.Tasks;
using BattleCardGameFramework;
using Newtonsoft.Json;

public partial class HubworldCloudModuleClient : IBattleGameClient
{
    async Task<BaseGameClientStateDTO> IBattleGameClient.GetPlayerState()
    {
        var method = GetType().GetMethod("GetPlayerState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated GetPlayerState method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.PlayCard(int cardId, string targetId)
    {
        var method = GetType().GetMethod("StageCard", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated StageCard method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId, targetId });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.Attack(int attackerCardId, string targetId)
    {
        throw new System.NotImplementedException();
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.EndTurn()
    {
        var method = GetType().GetMethod("EndTurn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated EndTurn method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.DrawCard()
    {
        var method = GetType().GetMethod("DrawCard", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated DrawCard method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.DiscardCard(int cardId)
    {
        throw new System.NotImplementedException();
    }

    public async Task<BaseGameClientStateDTO> GainShard()
    {
        var method = GetType().GetMethod("GainShard", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated GainShard method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    public async Task<BaseGameClientStateDTO> Delve(int pathIndex)
    {
        var method = GetType().GetMethod("Delve", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated Delve method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { pathIndex });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    public async Task<BaseGameClientStateDTO> Collect(int cardId, int collectType)
    {
        var method = GetType().GetMethod("Collect", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated Collect method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId, collectType });
        string json = await task;
        return JsonConvert.DeserializeObject<HubworldUIState>(json);
    }

    public async Task<string> CreateGame(object _, string player2Id, string player1DeckName = "Default", string player2DeckName = "Default")
    {
        var method = GetType().GetMethod("CreateGame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated CreateGame method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { player2Id, player1DeckName, player2DeckName });
        return await task;
    }
}