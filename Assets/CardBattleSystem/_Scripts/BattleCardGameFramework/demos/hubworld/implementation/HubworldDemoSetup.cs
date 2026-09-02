using UnityEngine;
using System.Collections.Generic;
using csbcgf;

namespace hubworld
{
    public class HubworldDemoSetup : MonoBehaviour
    {
        private void Start()
        {
            HubworldGameState state = new HubworldGameState();
            
            HubworldPlayer player1 = new HubworldPlayer();
            HubworldPlayer player2 = new HubworldPlayer();
            
            state.AddPlayer(player1);
            state.AddPlayer(player2);
            
            PopulateDeck(player1);
            PopulateDeck(player2);
            
            HubworldGame game = new HubworldGame(state);
            game.StartGame();
            
            // Draw 5 cards for each player
            foreach (HubworldPlayer p in state.Players)
            {
                for (int i = 0; i < 5; i++)
                {
                    ICardCollection network = p.GetCardCollection(HubworldCollectionKeys.Network);
                    ICardCollection council = p.GetCardCollection(HubworldCollectionKeys.Council);
                    if (!network.IsEmpty)
                    {
                        ICard card = network.First;
                        game.ExecuteSequentially(new List<IAction>
                        {
                            new RemoveCardFromCardCollectionAction(network, card),
                            new AddCardToCardCollectionAction(council, card)
                        });
                    }
                }
            }
            
            /*HubworldUIController uiController = Object.FindAnyObjectByType<HubworldUIController>();
            if (uiController != null)
            {
                // Note: Initialize(game) might not exist or might need update to cloud logic, 
                // but this setup script is for local demo testing.
                // For cloud, CardBattleManager handles it.
            }*/
        }

        private void PopulateDeck(HubworldPlayer player)
        {
            ICardCollection network = player.GetCardCollection(HubworldCollectionKeys.Network);
            for (int i = 0; i < 5; i++)
            {
                network.Add(new AgentCard(2, 0, 1));
                network.Add(new ObstacleCard(1, 1, 2));
                network.Add(new SourceCard(0, 2, 0));
            }
        }
    }
}