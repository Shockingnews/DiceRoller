using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DiceRoller
{
    internal class Program
    {
        static int[] betmoney = { 25, 50, 75, 100 };
        static Random Dice = new Random();
        static int money = 100;
        static int randomNumber = Dice.Next(1, 7);
        static int newBet;
        static void Main(string[] args)
        {
            
            while (money > 0)
            {
                Random Dice = new Random();
                int randomNumber = Dice.Next(1, 7);
                Console.WriteLine("Money: " + money);
                Console.WriteLine("Bet: 25" + " Bet: 50" + " Bet: 75" + " Bet: 100" + " Or custom");
                string bet = Console.ReadLine();
                
                if (newBet <= money | bet == "custom")
                {
                    if (bet == "25")
                    {
                        int newBet = int.Parse(bet);
                        Console.Clear();
                        Console.WriteLine("guess the number between 1-6: ");
                        string Guess = Console.ReadLine();

                        if (Guess != "1" & Guess != "2" & Guess != "3" & Guess != "4" & Guess != "5" & Guess != "6")
                        {
                            Console.WriteLine("invaild guess");
                        }
                        if (Guess == "1" | Guess == "2" | Guess == "3" | Guess == "4" | Guess == "5" | Guess == "6")
                        {
                            int numGuess = int.Parse(Guess);
                            if (numGuess == randomNumber)
                            {
                                money = money + newBet * 2;
                                Console.WriteLine("you win, The corect answer was: " + randomNumber + " your money is now: " + money);
                            }
                            else
                            {
                                money = money - newBet;
                                Console.WriteLine("you lose, The corect answer was: " + randomNumber);
                            }
                        }
                        
                        Console.WriteLine("press a button to continue");
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (bet == "50")
                    {
                        int newBet = int.Parse(bet);
                        Console.Clear();
                        Console.WriteLine("guess the number between 1-6: ");
                        string Guess = Console.ReadLine();

                        if (Guess != "1" & Guess != "2" & Guess != "3" & Guess != "4" & Guess != "5" & Guess != "6")
                        {
                            Console.WriteLine("invaild guess");
                        }
                        if (Guess == "1" | Guess == "2" | Guess == "3" | Guess == "4" | Guess == "5" | Guess == "6")
                        {
                            int numGuess = int.Parse(Guess);
                            if (numGuess == randomNumber)
                            {
                                money = money + newBet * 2;
                                Console.WriteLine("you win, The corect answer was: " + randomNumber + " your money is now: " + money);
                            }
                            else
                            {
                                money = money - newBet;
                                Console.WriteLine("you lose, The corect answer was: " + randomNumber);
                            }
                        }
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (bet == "75")
                    {
                        int newBet = int.Parse(bet);
                        Console.Clear();
                        Console.WriteLine("guess the number between 1-6: ");
                        string Guess = Console.ReadLine();

                        if (Guess != "1" & Guess != "2" & Guess != "3" & Guess != "4" & Guess != "5" & Guess != "6")
                        {
                            Console.WriteLine("invaild guess");
                        }
                        if (Guess == "1" | Guess == "2" | Guess == "3" | Guess == "4" | Guess == "5" | Guess == "6")
                        {
                            int numGuess = int.Parse(Guess);
                            if (numGuess == randomNumber)
                            {
                                money = money + newBet * 2;
                                Console.WriteLine("you win, The corect answer was: " + randomNumber + " your money is now: " + money);
                            }
                            else
                            {
                                money = money - newBet;
                                Console.WriteLine("you lose, The corect answer was: " + randomNumber);
                            }
                        }
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (bet == "100")
                    {
                        int newBet = int.Parse(bet);
                        Console.Clear();
                        Console.WriteLine("guess the number between 1-6: ");
                        string Guess = Console.ReadLine();

                        if (Guess != "1" & Guess != "2" & Guess != "3" & Guess != "4" & Guess != "5" & Guess != "6")
                        {
                            Console.WriteLine("invaild guess");
                        }
                        if (Guess == "1" | Guess == "2" | Guess == "3" | Guess == "4" | Guess == "5" | Guess == "6")
                        {
                            int numGuess = int.Parse(Guess);
                            if (numGuess == randomNumber)
                            {
                                money = money + newBet *2;
                                Console.WriteLine("you win, The corect answer was: " + randomNumber + " your money is now: " + money);
                            }
                            else
                            {
                                money = money - newBet;
                                Console.WriteLine("you lose, The corect answer was: " + randomNumber);
                            }
                        }
                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else if (bet == "custom")
                    {
                        Console.WriteLine("write a number between 0-" + money);
                        string writebet = Console.ReadLine();
                        int custombet = int.Parse(writebet);
                        Console.Clear();
                        
                        
                        if (custombet <= money) 
                        {
                            Console.WriteLine("guess the number between 1-6: ");
                            string Guess = Console.ReadLine();
                            if (Guess != "1" & Guess != "2" & Guess != "3" & Guess != "4" & Guess != "5" & Guess != "6")
                            {
                                Console.WriteLine("invaild guess");
                            }
                            if (Guess == "1" | Guess == "2" | Guess == "3" | Guess == "4" | Guess == "5" | Guess == "6")
                            {
                                int numGuess = int.Parse(Guess);
                                if (numGuess == randomNumber)
                                {
                                    money = money + custombet * 2;
                                    Console.WriteLine("you win, The corect answer was: " + randomNumber + " your money is now: " + money);
                                }
                                else
                                {
                                    money = money - custombet;
                                    Console.WriteLine("you lose, The corect answer was: " + randomNumber);
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("invaild number");
                        }


                        Console.ReadKey(true);
                        Console.Clear();
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("invaild comand");
                    }

                }


                else
                {
                    Console.WriteLine("invaild amount of money");
                }
            }
            if (money <= 0)
            {
                Console.WriteLine("ran out of money game over");
            }
        }
        static void yourGuess()
        {
            
            
        }
    }
}
