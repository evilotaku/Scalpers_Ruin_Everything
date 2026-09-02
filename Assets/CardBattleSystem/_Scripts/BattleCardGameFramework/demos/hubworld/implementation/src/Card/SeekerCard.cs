using csbcgf;

namespace hubworld
{
    public class SeekerCard : HubworldCard
    {
        public SeekerCard(int maxHandSize, int maxShards) : base(0, 0, 0)
        {
            isForged = true; // Seekers start forged/active
            AddComponent(new SeekerComponent(maxHandSize, maxShards));
        }

        protected SeekerCard() { }
    }

    public class SeekerComponent : CardComponent
    {
        public SeekerComponent(int maxHandSize, int maxShards)
        {
            AddStat(HubworldStatKeys.MaxHandSize, new Stat(maxHandSize, maxHandSize));
            AddStat(HubworldStatKeys.MaxShards, new Stat(maxShards, maxShards));
        }

        protected SeekerComponent() { }
    }
}