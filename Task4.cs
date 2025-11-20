using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4
{
    public class Player
    {
        public string playerName = "";
        public int level;
        public double health;

        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }
        public Player(string name, int lvl, double hp)
        {
            playerName = name;
            level = lvl;
            health = hp;
        }
        public void PrintPlayer()
        {
            Console.WriteLine("Player Name: " + playerName);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Health: " + health);
        }
    }
}
