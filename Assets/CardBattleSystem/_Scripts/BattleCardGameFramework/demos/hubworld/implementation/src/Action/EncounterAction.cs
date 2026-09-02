using csbcgf;
using Newtonsoft.Json;

namespace hubworld
{
    public class EncounterAction : csbcgf.Action<HubworldGameState>
    {
        [JsonProperty]
        protected HubworldPlayer rival;
        [JsonProperty]
        protected string gridSlotKey;

        protected EncounterAction() { }

        public EncounterAction(HubworldPlayer rival, string gridSlotKey)
        {
            this.rival = rival;
            this.gridSlotKey = gridSlotKey;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            ICard card = rival.GetCardCollection(gridSlotKey).First;
            if (card is HubworldCard hc)
            {
                if (!hc.IsForged)
                {
                    game.Execute(new ForgeAction(hc));
                }
                
                if (card is ObstacleCard)
                {
                    game.State.ActivePlayer.AddStat(HubworldStatKeys.Heat, new Stat(1, 0));
                }
            }
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return rival != null && !rival.GetCardCollection(gridSlotKey).IsEmpty;
        }
    }
}