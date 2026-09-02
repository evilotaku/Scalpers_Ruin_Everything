using csbcgf;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace hubworld
{
    public class DelveAction : HubworldAction
    {
        [JsonProperty]
        public int PathIndex { get; private set; }

        protected DelveAction() { }

        public DelveAction(int pathIndex)
        {
            PathIndex = pathIndex;
        }

        public override void Execute(IGame<HubworldGameState> game)
        {
            // Spend 1 action point and end turn handled by base
            // But we want to delve BEFORE ending the turn.
            // So we don't call base.Execute(game) yet, or we override it.
            
            game.State.ActivePlayer.AddStat(HubworldStatKeys.Actions, new Stat(-1, 0));

            HubworldPlayer rival = (HubworldPlayer)game.State.NonActivePlayers.First();
            
            // Path: Row 0, 1, 2 for the given PathIndex (column)
            string[] rowKeys = { "0", "1", "2" };
            bool delveEnded = false;

            for (int r = 0; r < 3; r++)
            {
                string slotKey = $"Grid_{r}_{PathIndex}";
                ICardCollection slot = rival.GetCardCollection(slotKey);
                
                if (!slot.IsEmpty)
                {
                    var encounter = new EncounterAction(rival, slotKey);
                    game.Execute(encounter);
                    
                    if (encounter.IsAborted)
                    {
                        delveEnded = true;
                        break;
                    }
                }
            }

            if (!delveEnded)
            {
                string districtKey = PathIndex switch
                {
                    0 => HubworldCollectionKeys.Council,
                    1 => HubworldCollectionKeys.Network,
                    2 => HubworldCollectionKeys.Archives,
                    _ => HubworldCollectionKeys.Network
                };
                game.Execute(new BreachAction(rival, districtKey));
            }

            game.Execute(new EndAction());
        }

        public override bool IsExecutable(HubworldGameState gameState)
        {
            return gameState.ActivePlayer.GetValue(HubworldStatKeys.Actions) > 0;
        }
    }
}