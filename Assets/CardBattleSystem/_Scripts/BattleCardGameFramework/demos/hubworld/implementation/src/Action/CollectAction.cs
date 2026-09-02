using csbcgf;
using System.Collections.Generic;

namespace hubworld
{
    public enum CollectType { Card, Shard }

    public class CollectAction : csbcgf.Action<HubworldGameState>
    {
        public HubworldCard Card { get; }
        public CollectType Type { get; }

        public CollectAction(HubworldCard card, CollectType type)
        {
            Card = card;
            Type = type;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            HubworldPlayer player = game.State.ActivePlayer;
            if (Type == CollectType.Card)
            {
                ICardCollection network = player.GetCardCollection(HubworldCollectionKeys.Network);
                ICardCollection council = player.GetCardCollection(HubworldCollectionKeys.Council);
                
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
                }
            }
            else
            {
                int currentShards = player.GetValue(HubworldStatKeys.Shards);
                int maxShards = player.GetValue(HubworldStatKeys.MaxShards);
                if (currentShards < maxShards)
                {
                    player.AddStat(HubworldStatKeys.Shards, new Stat(1, 0));
                }
            }
            
            // Collect Action usually exhausts the card
            Card.IsExhausted = true;
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return Card != null && Card.IsForged && !Card.IsExhausted;
        }
    }
}