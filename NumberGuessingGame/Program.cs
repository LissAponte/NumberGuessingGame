using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

namespace NumberGuessingGame
{
    public class Program
    {
       

        static void Main(string[] args)
        {
            GameLogic gl = new GameLogic();
           
            Console.WriteLine("Welcome to the Number Guessing Game!");
            //Only using name for greeting purposes
            Console.WriteLine("Please enter your name: ");

            string name = Console.ReadLine();   

            Console.WriteLine("Hello, " + name + " Start game?: (y/n)");

            string startGame = Console.ReadLine();

            if (startGame == "y")
            {
                Console.WriteLine("Game starting!");
                gl.Run();

            }
            else if(startGame == "n")
            {
                //has the option of exiting the game before starting
                Console.WriteLine($"Awww. Goodbye {name}!");
                System.Environment.Exit(0);

            }
            

        }


    }
}
