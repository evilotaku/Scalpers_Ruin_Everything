using csbcgf;
using System.Collections.Generic;
using System.Linq;

namespace hubworld
{
    public class RefreshAction : csbcgf.Action<HubworldGameState>
    {
        public RefreshAction() { }

        public override void Execute(IGame<HubworldGameState> game)
        {
            HubworldPlayer player = game.State.ActivePlayer;
            
            // Reset Actions to 3
            int currentActions = player.GetValue(HubworldStatKeys.Actions);
            player.AddStat(HubworldStatKeys.Actions, new Stat(3 - currentActions, 0));

            // Gain 1 Shard (cap at MaxShards)
            int currentShards = player.GetValue(HubworldStatKeys.Shards);
            int maxShards = player.GetValue(HubworldStatKeys.MaxShards);
            if (currentShards < maxShards)
            {
                player.AddStat(HubworldStatKeys.Shards, new Stat(1, 0));
            }

            // Draw 1 card
            ICardCollection network = player.GetCardCollection(HubworldCollectionKeys.Network);
            ICardCollection council = player.GetCardCollection(HubworldCollectionKeys.Council);
            int maxHandSize = player.GetValue(HubworldStatKeys.MaxHandSize);
            
            if (network.IsEmpty)
            {
                game.Execute(new GameOverEvent());
            }
            else
            {
                ICard card = network.First;
                game.ExecuteSequentially(new List<IAction>
                {
                    new RemoveCardFromCardCollectionAction(network, card),
                    new AddCardToCardCollectionAction(council, card)
                });

                // Discard down to MaxHandSize if Council full
                while (council.Size > maxHandSize)
                {
                    ICard toDiscard = council.Last;
                    game.ExecuteSequentially(new List<IAction>
                    {
                        new RemoveCardFromCardCollectionAction(council, toDiscard),
                        new AddCardToCardCollectionAction(player.GetCardCollection(HubworldCollectionKeys.Scrap), toDiscard)
                    });
                }
            }

            // Unexhaust all forged cards
            foreach (ICard card in player.AllCards)
            {
                if (card is HubworldCard hc && hc.IsForged)
                {
                    hc.IsExhausted = false;
                }
            }
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return true;
        }
    }
}