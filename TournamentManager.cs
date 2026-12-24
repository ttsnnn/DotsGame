using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_2_DotsGame
{
    internal class TournamentManager
    {
        public bool IsTournamentActive { get; private set; } = false;

        public void StartTournament(List<PlayerStats> players)
        {
            IsTournamentActive = true;
            foreach (var p in players)
            {
                p.Score = 0;
                p.Steps = 0;
                p.Distance = 0;
            }
        }

        public PlayerStats CheckForTournamentWinner(List<PlayerStats> players)
        {
            if (!IsTournamentActive || players == null || players.Count == 0)
                return null;

            var winner = players.FirstOrDefault(p => p.Score >= 200);
            if (winner != null)
            {
                IsTournamentActive = false;
                return winner;
            }

            return null;
        }

        public void ResetTournament(List<PlayerStats> players)
        {
            IsTournamentActive = false;
            foreach (var p in players)
            {
                p.Score = 0;
                p.Steps = 0;
                p.Distance = 0;
            }
        }
    }
}
