using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prog1Proj2ChrisFrench0259182
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string studio = "Hungry Lion Entertainment";
            string gameTitle = "Magnium Oops-Us";
            string Character = "Chris";
            int score = 0;
            int health = 80;
            int speed = 5;
            int attack = 500;


            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine($"{studio} presents for your entertainment... {gameTitle}");
                Console.ReadKey();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue; 
            Console.WriteLine("{0,0}{1,13}{2,9}{3,12}{4,9}", "Name", "Score", "Life", "Agility", "Attack");
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", Character, score, health, speed, attack);

            Console.WriteLine("As a bright faced fresh adventurer you srt off on your first grand adventure!");
            Console.ReadKey();
            Console.WriteLine("Grabbing your trusty pot lid and sharpened stick you hit the road to earn hard fought riches!");
            Console.ReadKey();
            Console.WriteLine("Oh Noes!!  a wild and unruly RagaMuffin has appeared and is bitter it is Lemon Surprise... the suprise is PAIN!!!!!!!!!!!!");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Black;

            Console.WriteLine("Battle is Joined!");
            Console.ReadKey();
            Console.WriteLine("Lemon Suprise attacks you for 15 damage");
            Console.Beep();
            health = health - 15;

            Console.ReadKey();
            // stat update 1
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine($"{studio} presents for your entertainment... {gameTitle}");
           
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("{0,0}{1,13}{2,9}{3,12}{4,9}", "Name", "Score", "Life", "Agility", "Attack");
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", Character, score, health, speed, attack);

            Console.WriteLine("As a bright faced fresh adventurer you srt off on your first grand adventure!");
            
            Console.WriteLine("Grabbing your trusty pot lid and sharpened stick you hit the road to earn hard fought riches!");
           
            Console.WriteLine("Oh Noes!!  a wild and unruly RagaMuffin has appeared and is bitter it is Lemon Surprise... the suprise is PAIN!!!!!!!!!!!!");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Black;

            Console.WriteLine("Battle is Joined!");
           
            Console.WriteLine("RagaMuffin attacks you for 15 damage");
              
              
            Console.WriteLine("you attack with your sharpened stick schewering RagaMuffin doing 500 damage ");
            Console.Beep();
            Console.WriteLine("RagaMuffin is defeated you gain Tart Treat plus 30 life ");
            health = health + 30;
            score = score + 50;
            Console.ReadKey();

            // stat update 2

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine($"{studio} presents for your entertainment... {gameTitle}");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("{0,0}{1,13}{2,9}{3,12}{4,9}", "Name", "Score", "Life", "Agility", "Attack");
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", Character, score, health, speed, attack);

            Console.WriteLine("As a bright faced fresh adventurer you srt off on your first grand adventure!");

            Console.WriteLine("Grabbing your trusty pot lid and sharpened stick you hit the road to earn hard fought riches!");

            Console.WriteLine("Oh Noes!!  a wild and unruly RagaMuffin has appeared and is bitter it is Lemon Surprise... the suprise is PAIN!!!!!!!!!!!!");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.BackgroundColor = ConsoleColor.Black;

            Console.WriteLine("Battle is Joined!");

            Console.WriteLine("RagaMuffin attacks you for 15 damage");


            Console.WriteLine("you attack with your sharpened stick schewering RagaMuffin doing 500 damage ");

            Console.WriteLine("RagaMuffin is defeated you gain Tart Treat plus 30 life ");


            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine("You continue on your adventure!");
            Console.ReadKey();
            Console.WriteLine("Your Buddy, Beffy Stu Who, the Barbarian who's IQ is only 2 ");
            Console.WriteLine("waves you over to the lunch counter and offers to buy uou lunch ");
            Console.WriteLine(" 'I owes you lunch from the other day...' Stu says, and plops a plate of baloney sandwhiches down in front of you. ");
            Console.WriteLine("What a winfall!  you gain 80 health and a score increase of 150 points! ");
            health = health + 50;
            score = score + 150;
            Console.ReadKey();

            // Stat update 3

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine($"{studio} presents for your entertainment... {gameTitle}");

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("{0,0}{1,13}{2,9}{3,12}{4,9}", "Name", "Score", "Life", "Agility", "Attack");
            Console.WriteLine("{0,0}{1,10}{2,10}{3,10}{4,10}", Character, score, health, speed, attack);



            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("You continue on your adventure!");
            Console.ReadKey();
            Console.WriteLine("Your Buddy, Beffy Stu Who, the Barbarian who's IQ is only 2 ");
            Console.WriteLine("waves you over to the lunch counter and offers to buy uou lunch ");
            Console.WriteLine(" 'I owes you lunch from the other day...' Stu says, and plops a plate of baloney sandwhiches down in front of you.");
            Console.WriteLine("What a winfall!  you gain 80 health and a score increase of 150 points! ");

            Console.ReadKey();

            Console.ForegroundColor = ConsoleColor.Black;
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("Congragulations you reached 200 score points you are winner full of Baloney! Go home and sleep it off adventure more tomorrow!");
            Console.ReadKey();
        }

    }
    
}
