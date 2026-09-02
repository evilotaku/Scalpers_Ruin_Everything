using csbcgf;

namespace hubworld
{
    public class ForgeAction : csbcgf.Action<HubworldGameState>
    {
        public HubworldCard Card { get; }

        public ForgeAction(HubworldCard card)
        {
            Card = card;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            Card.IsForged = true;
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return Card != null && !Card.IsForged;
        }
    }
}