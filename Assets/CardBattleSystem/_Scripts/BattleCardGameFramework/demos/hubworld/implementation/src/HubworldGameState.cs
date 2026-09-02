using System.Linq;
using csbcgf;
using Newtonsoft.Json;

namespace hubworld
{
    public class HubworldGameState : GameState
    {
        [JsonProperty]
        protected int activePlayerIndex;

        protected HubworldGameState() { }

        public HubworldGameState(bool _ = true) : base(_)
        {
            activePlayerIndex = 0;
        }

        [JsonIgnore]
        public int ActivePlayerIndex
        {
            get => activePlayerIndex;
            set => activePlayerIndex = value;
        }

        [JsonIgnore]
        public HubworldPlayer ActivePlayer
        {
            get => (HubworldPlayer)Players.ElementAt(activePlayerIndex);
            set => activePlayerIndex = Players.ToList().IndexOf(value);
        }

        [JsonIgnore]
        public System.Collections.Generic.IEnumerable<HubworldPlayer> NonActivePlayers => Players.Cast<HubworldPlayer>().Where(p => p != ActivePlayer);
    }
}
