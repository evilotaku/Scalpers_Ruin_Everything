using csbcgf;

namespace hubworld
{
    public class HubworldCardComponent : CardComponent
    {
        protected HubworldCardComponent() { }

        public HubworldCardComponent(int shardCost, int scrapCost, int barrier) : base(true)
        {
            AddStat(HubworldStatKeys.ShardCost, new Stat(shardCost, shardCost));
            AddStat(HubworldStatKeys.ScrapCost, new Stat(scrapCost, scrapCost));
            AddStat(HubworldStatKeys.Barrier, new Stat(barrier, barrier));
        }
    }
}
