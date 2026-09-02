using System.Collections.Generic;
using csbcgf;
using Newtonsoft.Json;

namespace hubworld
{
    public class HubworldPlayer : Player
    {
        [JsonProperty]
        public bool HasDelvedThisGame { get; set; }

        protected HubworldPlayer() { }

        public HubworldPlayer(bool _ = true) : base(_)
        {
            AddStat(HubworldStatKeys.Actions, new Stat(3, 3));
            AddStat(HubworldStatKeys.Shards, new Stat(5, 5));
            AddStat(HubworldStatKeys.Heat, new Stat(0, 0));
            AddStat(HubworldStatKeys.Score, new Stat(0, 0));
            AddStat(HubworldStatKeys.MaxHandSize, new Stat(5, 5));
            AddStat(HubworldStatKeys.MaxShards, new Stat(10, 10));

            AddCardCollection(HubworldCollectionKeys.Network, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Council, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Archives, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Scrap, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.ScoreArea, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.SeekerSlot, new CardCollection());

            AddCardCollection(HubworldCollectionKeys.Grid_0_0, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_0_1, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_0_2, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_1_0, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_1_1, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_1_2, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_2_0, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_2_1, new CardCollection());
            AddCardCollection(HubworldCollectionKeys.Grid_2_2, new CardCollection());
        }
    }
}
