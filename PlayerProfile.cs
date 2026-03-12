using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз1._2
{
    internal class PlayerProfile
    {
        public string PlayerName { get; private set; }
        public int MaxLevel { get; set; }  
        public int Score { get; set; }

        
        public PlayerProfile(string playerName, int maxLevel, int score)
        {
            PlayerName = playerName;
            MaxLevel = maxLevel;
            Score = score;
        }

       
        public override string ToString()
        {
            return $"Игрок: {PlayerName}, Макс. уровень: {MaxLevel}, Счёт: {Score}";
        }
    }
}
