using csbcgf;
using System.Collections.Generic;

namespace hubworld
{
    public class DrawAction : HubworldAction
    {
        public DrawAction() { }

        public override void Execute(IGame<HubworldGameState> game)
        {
            base.Execute(game);
            HubworldPlayer player = game.State.ActivePlayer;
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

        public override bool IsExecutable(HubworldGameState gameState)
        {
            HubworldPlayer player = gameState.ActivePlayer;
            return base.IsExecutable(gameState) 
                && !player.GetCardCollection(HubworldCollectionKeys.Network).IsEmpty
                && !player.GetCardCollection(HubworldCollectionKeys.Council).IsFull;
        }
    }
}