using csbcgf;
using System.Linq;

namespace hubworld
{
    public class EndAction : csbcgf.Action<HubworldGameState>
{
        public EndAction() { }

        public override void Execute(IGame<HubworldGameState> game)
        {
            game.State.ActivePlayerIndex = (game.State.ActivePlayerIndex + 1) % game.State.Players.Count();
            
            HubworldPlayer nextPlayer = game.State.ActivePlayer;
if (nextPlayer.GetValue(HubworldStatKeys.Actions) <= 0)
            {
                game.Execute(new RefreshAction());
            }
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return true;
        }
    }
}
