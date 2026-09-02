using System.Threading.Tasks;
using BattleCardGameFramework;
using Newtonsoft.Json;
using mahjong;

public partial class MahjongCloudModuleClient : IBattleGameClient
{
    private static readonly System.Type s_DTOType = typeof(MahjongUIState);

    async Task<BaseGameClientStateDTO> IBattleGameClient.GetPlayerState()
    {
        var method = GetType().GetMethod("GetPlayerState", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated GetPlayerState method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        //string json = await GetPlayerState(default);
        return JsonConvert.DeserializeObject<MahjongUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.DrawCard()
    {
        var method = GetType().GetMethod("DrawTile", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated DrawTile method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { });
        string json = await task;
        return JsonConvert.DeserializeObject<MahjongUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.PlayCard(int cardId, string targetId)
    {
        var method = GetType().GetMethod("DiscardTile", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated DiscardTile method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId });
        string json = await task;
        return JsonConvert.DeserializeObject<MahjongUIState>(json);
    }

    async Task<BaseGameClientStateDTO> IBattleGameClient.DiscardCard(int cardId)
    {
        var method = GetType().GetMethod("DiscardTile", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        if (method == null) throw new System.Exception("Generated DiscardTile method not found");
        var task = (Task<string>)method.Invoke(this, new object[] { cardId });
        string json = await task;
        return JsonConvert.DeserializeObject<MahjongUIState>(json);
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.Attack(int attackerCardId, string targetId)
    {
        throw new System.NotSupportedException("Mahjong does not support Attack action");
    }

    Task<BaseGameClientStateDTO> IBattleGameClient.EndTurn()
    {
        throw new System.NotSupportedException("Mahjong does not have a separate EndTurn action; it happens automatically after discard");
    }
}


