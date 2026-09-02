using csbcgf;
using Newtonsoft.Json;

namespace hubworld
{
    public abstract class HubworldAction : csbcgf.Action<HubworldGameState>
    {
        protected HubworldAction() { }

        protected HubworldAction(bool isAborted) : base(isAborted) { }

        public override void Execute(IGame<HubworldGameState> game)
        {
            game.State.ActivePlayer.AddStat(HubworldStatKeys.Actions, new Stat(-1, 0));
            game.Execute(new EndAction());
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return !isAborted && gameState.ActivePlayer.GetValue(HubworldStatKeys.Actions) > 0;
        }
    }
}