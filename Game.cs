using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз1._2
{
    internal class Game
    {
        public static class GameManager
        {
            private static readonly Random random = new Random();

            public static void PlayGuessNumberGame(PlayerProfile player, int level)
            {               
                int maxRange = GetMaxRangeForLevel(level);

                int secretNumber = random.Next(1, maxRange + 1); 

                Console.WriteLine($"\n--- Игра \"Угадай число\" (уровень {level}) ---");
                Console.WriteLine($"Загадано число от 1 до {maxRange}. Угадайте");

                int guess;
                int attempts = 0;
             
                do
                {
                    Console.Write("Ваше предположение: ");

                    while (!int.TryParse(Console.ReadLine(), out guess) || guess < 1 || guess > maxRange)
                    {
                        Console.Write($"Введите число от 1 до {maxRange}: ");
                    }

                    attempts++;

                    if (guess < secretNumber)
                    {
                        Console.WriteLine("Больше.");
                    }
                    else if (guess > secretNumber)
                    {
                        Console.WriteLine("Меньше.");
                    }
                    else
                    {
                        Console.WriteLine($"Йес! Вы угадали число за {attempts} попыток!");
                    }

                } while (guess != secretNumber);

                int pointsEarned = level * level * 10;
                player.Score += pointsEarned;
                Console.WriteLine($"Начислено очков: {pointsEarned}");

                if (level == player.MaxLevel && player.MaxLevel < 5)
                {
                    player.MaxLevel++;
                    Console.WriteLine($"Ура! Максимальный уровень повышен до {player.MaxLevel}!");
                }
            }


            private static int GetMaxRangeForLevel(int level)
            {
                return level switch
                {
                    1 => 10,
                    2 => 50,
                    3 => 100,
                    4 => 250,
                    5 => 1000,
                    _ => 10 
                };
            }

            public static int GetLevelFromUser(int maxLevel)
            {
                Console.WriteLine($"\nДоступные уровни: 1..{maxLevel}");
                Console.Write($"Введите уровень (1..{maxLevel}): ");

                int selectedLevel;
                while (!int.TryParse(Console.ReadLine(), out selectedLevel) ||
                       selectedLevel < 1 || selectedLevel > maxLevel)
                {
                    Console.Write($"Неверный ввод. Введите уровень (1..{maxLevel}): ");
                }

                return selectedLevel;
            }
        }
    }

}
