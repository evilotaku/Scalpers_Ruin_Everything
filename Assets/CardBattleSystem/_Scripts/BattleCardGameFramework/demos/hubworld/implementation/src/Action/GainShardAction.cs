using csbcgf;

namespace hubworld
{
    public class GainShardAction : HubworldAction
    {
        public GainShardAction() { }

        public override void Execute(IGame<HubworldGameState> game)
        {
            base.Execute(game);
            game.State.ActivePlayer.AddStat(HubworldStatKeys.Shards, new Stat(1, 0));
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return base.IsExecutable(gameState);
        }
    }
}