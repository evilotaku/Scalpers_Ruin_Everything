using Newtonsoft.Json;
using hubworld;

namespace csbcgf
{
    public class MultiplayerHubworldPlayer : HubworldPlayer
    {
        [JsonProperty]
        public string PlayerId { get; set; } = string.Empty;

        protected MultiplayerHubworldPlayer() { }

        public MultiplayerHubworldPlayer(string playerId) : base(true)
        {
            this.PlayerId = playerId;
        }
    }
}
