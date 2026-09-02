using csbcgf;

namespace hubworld
{
    public class HubworldGame : Game<HubworldGameState>
    {
        public bool IsGameOver => base.isGameOver;

        protected HubworldGame() { }

        public HubworldGame(HubworldGameState state) : base(state)
        {
        }

        public void StartGame()
        {
            foreach (IPlayer player in State.Players)
            {
                player.GetCardCollection(HubworldCollectionKeys.Network).Shuffle();
                // Draw initial cards could be implemented here if DrawCardAction existed.
            }
        }
    }
}
