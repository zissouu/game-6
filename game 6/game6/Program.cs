using System;
using System.Collections.Generic;

namespace StreetGangWar
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Chicago Street War";
            Game game = new Game();
            game.Start();
        }
    }

    class Game
    {
        private string playerName;
        private int respect = 50;
        private bool gameOver = false;

        public void Start()
        {
            Console.WriteLine("Southside Chicago. Turf lines are drawn in blood. Respect is currency, and you're broke.");
            Console.Write("Name your street alias: ");
            playerName = Console.ReadLine();

            Console.WriteLine($"\nWelcome, {playerName}. Time to earn your stripes.\n");
            FirstChoice();
        }

        private void FirstChoice()
        {
            Console.WriteLine("A rival crew rolled through your block last night tagging walls and talking trash. What do you do?\n");
            Console.WriteLine("1) Go confront them directly");
            Console.WriteLine("2) Plan a quiet night ambush");
            Console.WriteLine("3) Let it slide for now");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    DirectConfrontation();
                    break;
                case "2":
                    Ambush();
                    break;
                case "3":
                    LetItSlide();
                    break;
                default:
                    InvalidInput(FirstChoice);
                    break;
            }
        }

        private void DirectConfrontation()
        {
            Console.WriteLine("\nYou and your crew roll up bold. The rival gang laughs—bad move.");
            respect -= 15;
            Console.WriteLine("You're outnumbered and take a beating. Respect drops.");
            NextStep();
        }

        private void Ambush()
        {
            Console.WriteLine("\nYou wait for the right moment, strike fast, and vanish. Classic move.");
            respect += 20;
            Console.WriteLine("Rivals take the hit. Respect rises.");
            NextStep();
        }

        private void LetItSlide()
        {
            Console.WriteLine("\nYou keep your cool. But the streets don't respect patience.");
            respect -= 10;
            NextStep();
        }

        private void NextStep()
        {
            if (respect >= 80)
            {
                Victory();
                return;
            }
            if (respect <= 0)
            {
                Defeat();
                return;
            }

            Console.WriteLine($"\nCurrent Respect: {respect}");
            Console.WriteLine("A chance to move product comes your way. It's risky but pays.");
            Console.WriteLine("1) Take the deal");
            Console.WriteLine("2) Stay clean and hustle legit");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine("\nThe deal goes south, cops hit the block.");
                    respect -= 20;
                    break;
                case "2":
                    Console.WriteLine("\nSlow grind builds trust on the streets.");
                    respect += 10;
                    break;
                default:
                    InvalidInput(NextStep);
                    return;
            }

            NextStep();
        }

        private void Victory()
        {
            Console.WriteLine($"\n{playerName}, you climbed from nobody to shot-caller. The streets know your name.");
            EndGame();
        }

        private void Defeat()
        {
            Console.WriteLine("\nYou lost your respect and your crew. The streets forget you fast.");
            EndGame();
        }

        private void EndGame()
        {
            Console.WriteLine("Game Over.");
            gameOver = true;
        }

        private void InvalidInput(Action retryMethod)
        {
            Console.WriteLine("Invalid option. Try again.");
            retryMethod();
        }
    }
}
