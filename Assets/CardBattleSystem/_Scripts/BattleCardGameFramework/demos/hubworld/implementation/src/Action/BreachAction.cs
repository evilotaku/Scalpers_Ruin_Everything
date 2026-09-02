using csbcgf;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace hubworld
{
    public class BreachAction : csbcgf.Action<HubworldGameState>
    {
        [JsonProperty]
        protected HubworldPlayer rival;
        [JsonProperty]
        protected string districtKey;

        protected BreachAction() { }

        public BreachAction(HubworldPlayer rival, string districtKey)
        {
            this.rival = rival;
            this.districtKey = districtKey;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            ICardCollection district = rival.GetCardCollection(districtKey);
            if (!district.IsEmpty)
            {
                ICard agent = district.Cards.FirstOrDefault(c => c is AgentCard);
                if (agent != null)
                {
                    game.ExecuteSequentially(new List<IAction>
                    {
                        new RemoveCardFromCardCollectionAction(district, agent),
                        new AddCardToCardCollectionAction(game.State.ActivePlayer.GetCardCollection(HubworldCollectionKeys.ScoreArea), agent)
                    });
                    game.State.ActivePlayer.AddStat(HubworldStatKeys.Score, new Stat(1, 0));
                }
            }
            
            // Breach also generates heat
            game.State.ActivePlayer.AddStat(HubworldStatKeys.Heat, new Stat(1, 0));
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return rival != null;
        }
    }
}