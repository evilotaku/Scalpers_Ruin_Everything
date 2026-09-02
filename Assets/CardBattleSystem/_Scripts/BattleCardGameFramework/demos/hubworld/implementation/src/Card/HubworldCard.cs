using csbcgf;
using Newtonsoft.Json;

namespace hubworld
{
    public class HubworldCard : Card
    {
        [JsonProperty]
        protected bool isForged;
        
        [JsonProperty]
        protected bool isExhausted;

        protected HubworldCard() { }

        public HubworldCard(int shardCost, int scrapCost, int barrier) : base(true)
        {
            isForged = false;
            isExhausted = false;
            AddComponent(new HubworldCardComponent(shardCost, scrapCost, barrier));
        }

        [JsonIgnore]
        public bool IsForged
        {
            get => isForged;
            set => isForged = value;
        }

        [JsonIgnore]
        public bool IsExhausted
        {
            get => isExhausted;
            set => isExhausted = value;
        }
    }
}
