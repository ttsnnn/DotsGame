using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_DotsGame
{
    internal class PlayerStats
    {
        public string Name { get; set; }
        public int Score { get; set; }
        public int Steps { get; set; }
        public double Distance { get; set; }
        public int TournamentWins { get; set; }
        public int Level { get; set; }
        public int NormalWins { get; set; }

        public PlayerStats(string name)
        {
            Name = name;
            ResetAll();
        }

        public void AddScore(int points) => Score += points;
        public void AddDistance(double dist) => Distance += dist;

        public void ResetRound()
        {
            Score = 0;
            Steps = 0;
            Distance = 0.0;
        }

        public void ResetAll()
        {
            ResetRound();
            TournamentWins = 0;
            NormalWins = 0;
            Level = 1;
        }
    }
}