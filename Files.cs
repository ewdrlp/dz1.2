using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз1._2
{
    internal class Files   
    {
        public static class FileManager
        {
            private const string PlayersFileName = "players.txt";

            public static List<PlayerProfile> LoadPlayersFromFile()
            {
                var players = new List<PlayerProfile>();

                if (!File.Exists(PlayersFileName))
                    return players;

                string[] lines = File.ReadAllLines(PlayersFileName);
                int i = 0;

                while (i < lines.Length)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                    {
                        i++;
                        continue;
                    }

                    if (i + 2 < lines.Length)
                    {
                        string nameLine = lines[i].Trim();
                        string levelLine = lines[i + 1].Trim();
                        string scoreLine = lines[i + 2].Trim();

                        if (nameLine.StartsWith("PlayerName:") &&
                            levelLine.StartsWith("MaxLevel:") &&
                            scoreLine.StartsWith("Score:"))
                        {
                            string playerName = nameLine.Substring("PlayerName:".Length).Trim();

                            if (int.TryParse(levelLine.Substring("MaxLevel:".Length).Trim(), out int maxLevel) &&
                                int.TryParse(scoreLine.Substring("Score:".Length).Trim(), out int score))
                            {
                                players.Add(new PlayerProfile(playerName, maxLevel, score));
                            }
                        }

                        i += 3;

                        if (i < lines.Length && lines[i].Trim() == "---")
                            i++;
                    }
                    else
                    {
                        break; 
                    }
                }

                return players;
            }

            public static void SavePlayersToFile(List<PlayerProfile> players)
            {
                var lines = new List<string>();

                foreach (var player in players)
                {
                    lines.Add($"PlayerName: {player.PlayerName}");
                    lines.Add($"MaxLevel: {player.MaxLevel}");
                    lines.Add($"Score: {player.Score}");
                    lines.Add("---");
                }

                File.WriteAllLines(PlayersFileName, lines);
            }
        }
    }
}

