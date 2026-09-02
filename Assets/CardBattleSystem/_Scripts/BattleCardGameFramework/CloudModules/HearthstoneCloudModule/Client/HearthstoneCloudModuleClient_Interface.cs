using System.Threading.Tasks;
using BattleCardGameFramework;
using Newtonsoft.Json;

public partial class HearthstoneCloudModuleClient : IBattleGameClient
{
    async Task<BaseGameClientStateDTO> IBattleGameClient.GetPlayerState()
    {
        var method = GetType().GetMethod("GetPlayerState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated GetPlayerState method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HearthstoneUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.PlayCard(int cardId, string targetId)
    {
        var method = GetType().GetMethod("PlayCard", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated PlayCard method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId, targetId });
        string json = await task;
        return JsonConvert.DeserializeObject<HearthstoneUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.Attack(int attackerCardId, string targetId)
    {
        var method = GetType().GetMethod("Attack", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated Attack method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { attackerCardId, targetId });
        string json = await task;
        return JsonConvert.DeserializeObject<HearthstoneUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.EndTurn()
    {
        var method = GetType().GetMethod("EndTurn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated EndTurn method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<HearthstoneUIState>(json);
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.DrawCard()
    {
        throw new System.NotImplementedException();
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.DiscardCard(int cardId)
    {
        throw new System.NotImplementedException();
    }
}






