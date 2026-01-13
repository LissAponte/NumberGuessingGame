using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;


namespace NumberGuessingGame
{
    internal class GameLogic
    {
        //variables

         Random rand = new Random();
        int attempts { set; get; } = 5;
        string userInput { set; get; } = " ";
        int number { set; get; } = 0;

        const int min  = 1;
        int max { set; get; } = 0;

        List<int> guessedNumbers = new List<int>();


        //game logic

        
        public void Run()
        {

            Console.WriteLine("Welcome! Choose a level: (1)Easy, (2)Medium,(3) Hard");

            switch(Console.ReadLine())
            {
                case "1":
                    Easy();
                    break;
                case "2":
                    Medium();
                    break;
                case "3":
                    Hard();
                    break;
                default:
                    Console.WriteLine("Invalid input, please try again.");
                    Run();
                    break;
            }

        }


        //levels/difficulties
        public void Easy()
        {
            Console.WriteLine("Welcome to Easy mode!");
            randomizer(1, 10);
            maxAttemptMessage();
            Console.WriteLine("Please enter a number between 1 and 10: ");
            answerValidation();

        }
        public void Medium()
        {
            Console.WriteLine("Welcome to Medium mode!");
            randomizer(1, 50);
            maxAttemptMessage();
            Console.WriteLine("Please enter a number between 1 and 50: ");
            answerValidation();
        }
        public void Hard()
        {
            Console.WriteLine("Welcome to Hard mode!");

            randomizer(1, 100);
            maxAttemptMessage();
            Console.WriteLine("Please enter a number between 1 and 100: ");
            answerValidation();
        }


        //Repeated methods(Trying to keep it DRY and KISS)


        //ensuring if answer is invalid, it can looped back and re-asked
        public void answerValidation()
        { 
            userInput = Console.ReadLine();

            if (!int.TryParse(userInput, out int guess))
            {
                Console.WriteLine("Invalid input. Please enter a valid number: ");
                answerValidation();
            }
            if (guessedNumbers.Contains(guess))
            {
                Console.WriteLine("You already guessed that number![This does not decrease the attempts]");
                Console.WriteLine("Try again: ");
                attempts ++; //to not penalize for repeated guesses
                answerValidation();
            }
            else if (guess < min || guess > max)
            {
                Console.WriteLine($"Number out of range. Please enter a number between 1 and {max}: ");
                answerValidation();
            }
            else if (guess == number)
            {
                winMessage();
                newGame();
            }
            if (guess != number)
                if (guess < number)
                {
                    Console.WriteLine("Number was too low :^");
                }
                else if (guess > number)
                {
                    Console.WriteLine("Number was too high :^");
                }
            {
                wrongMessage();
                    Console.WriteLine("Try again(y/n):  ");
                guessedNumbers.Add(guess);
                choice();
                }
            
            }



        //randomizer method(keeps same number per round)
        public void randomizer(int min, int max)
        {
            this.max = max;
            number = rand.Next(min, max + 1);

        }

        //choice for new try used in all levels
        public void choice()
        {
            switch (Console.ReadLine())
            {
                case "y":
                    newTry();
                    break;
                case "n":
                    Console.WriteLine("Thanks for playing!");
                    Environment.Exit(0);
                    break;
            }
        }

        //max attempt message
                public void maxAttemptMessage()
        {
            Console.WriteLine($"You have {attempts} max attempts");
        }

        //attempts left message
        public void attemptsLeftMessage()
        {
                       Console.WriteLine($"You have {attempts} attempts left.");
        }

        //messages for win/lose(wrong guess) scenarios
        public void winMessage()
        {
            Console.WriteLine("You entered: " + Convert.ToInt32(userInput));
            Console.WriteLine("You win!");
            guessesMade();
            Console.WriteLine("New game? y/n");
            newGame();
        }

        public void wrongMessage()
        {
            attempts--;
            Console.WriteLine($"You have {attempts}  attempts left.");
           // Console.WriteLine($"correct answer: {number}");//testing purposes(worked but keeping in case of testing)
            Console.WriteLine("You entered: " + Convert.ToInt32(userInput));
           

        }

        //method for new tries(wont show the menu option again and stays in same level)
        public void newTry()
        {
            while (attempts > 0)
            {
                Console.WriteLine("Please enter a new number: ");
                answerValidation();
            } if (attempts == 0)
                {
                Console.WriteLine("Out of attempts! You lost :(");
                Console.WriteLine($"The correct answer: {number}");
                guessesMade();
                Console.WriteLine("New game?: (y/n): ");
                newGame();
            }
        }

        //new game method (will show the menu option again and reset the game)
        public void newGame()
        {
            switch(Console.ReadLine())
            {
                case "y":
                    attempts = 5;
                    guessedNumbers.Clear();
                    Run();
                    break;
                case "n":
                    Console.WriteLine("Thanks for playing!");
                    Environment.Exit(0);
                    break;
            }
          
        }

        //keeps track of the amount guesses made after each round(for win/lose scenarios)
        public void guessesMade()
        {
            int guessCount = guessedNumbers.Count();
            Console.WriteLine($"Guesses made: {guessCount}");
            
            Console.WriteLine();
        }
    }
}

