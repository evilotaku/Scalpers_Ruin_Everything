using System;
using System.Collections.Generic;

namespace BattleCardGameFramework
{
    // --- Hearthstone UI State ---
    [Serializable]
    public class HearthstoneUIState : BaseGameClientStateDTO
    {
        public HearthstonePlayerUIState YourState;
        public HearthstonePlayerUIState OpponentState;
    }

    [Serializable]
    public class HearthstonePlayerUIState
    {
        public string PlayerId;
        public int Mana;
        public int MaxMana;
        public int Life;
        public int MaxLife;
        public int DeckSize;
        public List<HearthstoneCardUIState> Hand;
        public List<HearthstoneCardUIState> Board;
        public List<HearthstoneCardUIState> Graveyard;
    }

    [Serializable]
    public class HearthstoneCardUIState
    {
        public int Id;
        public string CardType;
        public int ManaCost;
        public int Attack;
        public int Life;
        public bool IsReadyToAttack;
    }

    // --- Mahjong UI State ---
    [Serializable]
    public class MahjongUIState : BaseGameClientStateDTO
    {
        public int WallSize;
        public int ActivePlayerIndex;
        public MahjongPlayerUIState YourState;
        public List<MahjongPlayerUIState> OpponentStates;
    }

    [Serializable]
    public class MahjongPlayerUIState
    {
        public string PlayerId;
        public int HandSize;
        public List<MahjongTileUIState> Hand;
        public List<MahjongTileUIState> River;
    }

    [Serializable]
    public class MahjongTileUIState
    {
        public int Id;
        public int Suit;
        public int Value;
    }

    // --- Snap UI State ---
    [Serializable]
    public class SnapUIState : BaseGameClientStateDTO
    {
        public int CurrentTurn;
        public List<SnapLocationUIState> Locations;
        public SnapPlayerUIState YourState;
        public SnapPlayerUIState OpponentState;
    }

    [Serializable]
    public class SnapLocationUIState
    {
        public int Index;
        public string Name;
        public int YourPower;
        public int OpponentPower;
    }

    [Serializable]
    public class SnapPlayerUIState
    {
        public string PlayerId;
        public int Energy;
        public int MaxEnergy;
        public List<SnapCardUIState> Hand;
        public int DeckSize;
        public List<List<SnapCardUIState>> Boards;
        public List<List<SnapCardUIState>> Pendings;
    }

    [Serializable]
    public class SnapCardUIState
    {
        public int Id;
        public string CardType;
        public int Cost;
        public int Power;
        public bool IsRevealed;
    }

    // --- Hubworld UI State ---
    [Serializable]
    public class HubworldUIState : BaseGameClientStateDTO
    {
        public int ActivePlayerIndex;
        public HubworldPlayerUIState YourState;
        public HubworldPlayerUIState OpponentState;
    }

    [Serializable]
    public class HubworldPlayerUIState
    {
        public string PlayerId;
        public int Actions;
        public int Shards;
        public int Heat;
        public int Score;
        public int NetworkSize;
        public int ArchivesSize;
        public int ScrapSize;
        public List<HubworldCardUIState> Council;
        public List<HubworldCardUIState> Grid; // Size 9: 0-2 row 0, 3-5 row 1, 6-8 row 2
    }

    [Serializable]
    public class HubworldCardUIState
    {
        public int Id;
        public string CardType;
        public int ShardCost;
        public int ScrapCost;
        public int Barrier;
        public bool IsForged;
        public bool IsExhausted;
    }
}
