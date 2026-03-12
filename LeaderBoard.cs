using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз1._2
{
    internal class LeaderBoard
    {
        public static class LeaderboardManager
        {
            private const string LeaderboardFileName = "leaderboard.txt";
            public static void DisplayLeaderboard(List<PlayerProfile> players)
            {
                var sortedPlayers = players.OrderByDescending(p => p.Score).ToList();

                Console.WriteLine("\n=== ТАБЛИЦА ЛИДЕРОВ ===");
                Console.WriteLine("-----------------------------");
                Console.WriteLine($"{"Игрок",-15} | {"Уровень",-7} | {"Счёт",-10}");
                Console.WriteLine("-----------------------------");

                foreach (var player in sortedPlayers)
                {
                    Console.WriteLine($"{player.PlayerName,-15} | {player.MaxLevel,-7} | {player.Score,-10}");
                }

                SaveLeaderboardToFile(sortedPlayers);
            }

            private static void SaveLeaderboardToFile(List<PlayerProfile> players)
            {
                var lines = new List<string>();

                foreach (var player in players)
                {
                    lines.Add($"PlayerName: {player.PlayerName}");
                    lines.Add($"Level: {player.MaxLevel}");
                    lines.Add($"Score: {player.Score}");
                    lines.Add("---");
                }

                File.WriteAllLines(LeaderboardFileName, lines);
            }
        }
    }

}
