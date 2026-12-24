using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_DotsGame
{
    internal class GameState
    {
        public int BoardSize { get; set; }     
        public int CurrentLevel { get; set; }
        public int CurrentPlayerIndex { get; set; }  
        public bool TournamentMode { get; set; }

        public List<PlayerStats> Players { get; private set; }

        public GameState()
        {
            Players = new List<PlayerStats>
            {
                new PlayerStats("Player 1"),
                new PlayerStats("Player 2")
            };

            CurrentPlayerIndex = 0;
            BoardSize = 10;
            CurrentLevel = 1;
            TournamentMode = false;
        }

        public PlayerStats CurrentPlayer => Players[CurrentPlayerIndex];

        public void NextTurn()
        {
            CurrentPlayerIndex = (CurrentPlayerIndex + 1) % Players.Count;
        }

        public void IncreaseLevel()
        {
            CurrentLevel++;
            BoardSize += 5; 
            foreach (var player in Players)
                player.Level = CurrentLevel;
        }
        public void SetBoardSize(int newSize)
        {
            BoardSize = newSize;

            switch (newSize)
            {
                case 10: CurrentLevel = 1; break;
                case 15: CurrentLevel = 2; break;
                case 20: CurrentLevel = 3; break;
                case 25: CurrentLevel = 4; break;
                default: CurrentLevel = 1; break;
            }

            foreach (var player in Players)
                player.Level = CurrentLevel;
        }

        public void ResetGame()
        {
            foreach (var player in Players)
                player.ResetRound();

            CurrentPlayerIndex = 0;
        }
    }
}