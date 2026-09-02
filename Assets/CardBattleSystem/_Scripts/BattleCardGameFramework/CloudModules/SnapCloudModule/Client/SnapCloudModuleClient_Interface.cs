using System.Threading.Tasks;
using BattleCardGameFramework;
using Newtonsoft.Json;
using snap;

public partial class SnapCloudModuleClient : IBattleGameClient
{
    async Task<BaseGameClientStateDTO> IBattleGameClient.GetPlayerState()
    {
        var method = GetType().GetMethod("GetPlayerState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated GetPlayerState method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<SnapUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.PlayCard(int cardId, string targetId)
    {
        int locationIndex = 0;
        int.TryParse(targetId, out locationIndex);
        var method = GetType().GetMethod("PlayCard", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated PlayCard method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId, locationIndex });
        string json = await task;
        return JsonConvert.DeserializeObject<SnapUIState>(json);
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.Attack(int attackerCardId, string targetId)
    {
        throw new System.NotSupportedException("Snap does not support direct Attack action");
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.EndTurn()
    {
        var method = GetType().GetMethod("SubmitTurn", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated SubmitTurn method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<SnapUIState>(json);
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




