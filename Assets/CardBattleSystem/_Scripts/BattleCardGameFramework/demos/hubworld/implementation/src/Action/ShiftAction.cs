using csbcgf;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace hubworld
{
    public class ShiftAction : HubworldAction
    {
        [JsonProperty]
        protected string slotKey1;
        
        [JsonProperty]
        protected string slotKey2;

        protected ShiftAction() { }

        public ShiftAction(string slotKey1, string slotKey2)
        {
            this.slotKey1 = slotKey1;
            this.slotKey2 = slotKey2;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            base.Execute(game);
            HubworldPlayer player = game.State.ActivePlayer;
            ICardCollection slot1 = player.GetCardCollection(slotKey1);
            ICardCollection slot2 = player.GetCardCollection(slotKey2);

            ICard card1 = slot1.IsEmpty ? null : slot1.First;
            ICard card2 = slot2.IsEmpty ? null : slot2.First;

            List<IAction> actions = new List<IAction>();
            if (card1 != null) actions.Add(new RemoveCardFromCardCollectionAction(slot1, card1));
            if (card2 != null) actions.Add(new RemoveCardFromCardCollectionAction(slot2, card2));
            
            if (card1 != null) actions.Add(new AddCardToCardCollectionAction(slot2, card1));
            if (card2 != null) actions.Add(new AddCardToCardCollectionAction(slot1, card2));

            game.ExecuteSequentially(actions);
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return base.IsExecutable(gameState);
        }
    }
}