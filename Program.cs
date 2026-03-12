// See https://aka.ms/new-console-template for more information
using System.Threading.Channels;
using дз1._2;
using static дз1._2.Files;
using static дз1._2.Game;
using static дз1._2.LeaderBoard;

Console.WriteLine("Hello, World!");



static void Main(string[] args)
{
  List<PlayerProfile> players = FileManager.LoadPlayersFromFile();

  Console.Write("Введите имя игрока: ");
  string playerName = Console.ReadLine().Trim();

  PlayerProfile currentPlayer = players.FirstOrDefault(p => p.PlayerName.Equals(playerName, StringComparison.OrdinalIgnoreCase));

  if (currentPlayer == null)
  {
    currentPlayer = new PlayerProfile(playerName, 1, 0);
    players.Add(currentPlayer);
    Console.WriteLine($"Создан новый игрок: {currentPlayer}");
    FileManager.SavePlayersToFile(players);
  }
  else
  {
   Console.WriteLine($"Загружен игрок: {currentPlayer}");
  }

  bool exitGame = false;
  while (!exitGame)
  {
    int selectedLevel = GameManager.GetLevelFromUser(currentPlayer.MaxLevel);
    GameManager.PlayGuessNumberGame(currentPlayer, selectedLevel);
    FileManager.SavePlayersToFile(players);
    Console.WriteLine($"\nТекущие данные: Игрок {currentPlayer.PlayerName}, Макс. уровень {currentPlayer.MaxLevel}, Счёт {currentPlayer.Score}.");
    Console.WriteLine("1 - Выбрать уровень, 2 - Выйти");
    string choice = Console.ReadLine().Trim();
    if (choice == "2")
    {
     exitGame = true;
    }
  }
  Console.WriteLine("\nУровень сложности задания: 3");
  LeaderboardManager.DisplayLeaderboard(players);
  Console.WriteLine("\nНажмите любую клавишу для выхода...");
  Console.ReadKey();
}
    

Main(args);

