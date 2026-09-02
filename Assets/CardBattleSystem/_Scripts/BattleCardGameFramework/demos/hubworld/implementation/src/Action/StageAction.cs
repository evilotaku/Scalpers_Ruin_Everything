using csbcgf;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace hubworld
{
    public class StageAction : HubworldAction
    {
        [JsonProperty]
        protected ICard card;
        
        [JsonProperty]
        protected string gridSlotKey;

        protected StageAction() { }

        public StageAction(ICard card, string gridSlotKey)
        {
            this.card = card;
            this.gridSlotKey = gridSlotKey;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            base.Execute(game);
            HubworldPlayer player = game.State.ActivePlayer;
            ICardCollection council = player.GetCardCollection(HubworldCollectionKeys.Council);
            ICardCollection gridSlot = player.GetCardCollection(gridSlotKey);

            List<IAction> actions = new List<IAction>();

            if (!gridSlot.IsEmpty)
            {
                ICard existingCard = gridSlot.First;
                actions.Add(new RemoveCardFromCardCollectionAction(gridSlot, existingCard));
                
                if (existingCard is HubworldCard hubworldCard)
                {
                    if (hubworldCard.IsForged)
                    {
                        actions.Add(new AddCardToCardCollectionAction(player.GetCardCollection(HubworldCollectionKeys.Scrap), existingCard));
                    }
                    else
                    {
                        actions.Add(new AddCardToCardCollectionAction(player.GetCardCollection(HubworldCollectionKeys.Archives), existingCard));
                    }
                }
            }

            actions.Add(new RemoveCardFromCardCollectionAction(council, card));
            actions.Add(new AddCardToCardCollectionAction(gridSlot, card));
            
            game.ExecuteSequentially(actions);

            if (card is HubworldCard hc)
            {
                hc.IsForged = false;
                hc.IsExhausted = false;
            }
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            HubworldPlayer player = gameState.ActivePlayer;
            return base.IsExecutable(gameState)
                && player.GetCardCollection(HubworldCollectionKeys.Council).Contains(card);
        }
    }
}