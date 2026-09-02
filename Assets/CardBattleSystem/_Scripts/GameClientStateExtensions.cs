namespace BattleCardGameFramework
{
    public static class GameClientStateExtensions
    {
        public static HearthstoneUIState AsHearthstoneState(this BaseGameClientStateDTO state)
        {
            return state as HearthstoneUIState;
        }

        public static SnapUIState AsSnapState(this BaseGameClientStateDTO state)
        {
            return state as SnapUIState;
        }

        public static MahjongUIState AsMahjongState(this BaseGameClientStateDTO state)
        {
            return state as MahjongUIState;
        }

        public static HubworldUIState AsHubworldState(this BaseGameClientStateDTO state)
        {
            return state as HubworldUIState;
        }
    }
}
