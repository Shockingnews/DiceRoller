using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceRoller
{
    internal class Program
    {
        static int[] betmoney = { 25, 50, 75, 100 };
        static void Main(string[] args)
        {
            int money = 100;
            while (money > 0)
            {
                Console.WriteLine("Bet: 25", "Bet: 50", "Bet: 75", "Bet: 100", "Or custom" );
                string bet = Console.ReadLine();
                if (bet == "25")
                {
                    money = money - 25;
                }
                else if (bet == "50")
                {
                    money = money - 50;
                }
                else if (bet == "75")
                {
                    money = money - 75;
                }
                else if (bet == "100")
                {
                    money = money - 100;
                }
                else if (bet == "custom")
                {
                    string newbet = Console.ReadLine();
                    int custombet = int.Parse(newbet);
                    money = money - custombet;
                }
            }
        }
    }
}
