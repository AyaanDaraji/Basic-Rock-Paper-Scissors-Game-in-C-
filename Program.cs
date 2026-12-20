using static System.Runtime.InteropServices.JavaScript.JSType;

class program
{
    static void Main(string[] args)
    {

        // Rock,Paper & Scissors Game

        Console.WriteLine("Enter your name:");
        string name = Console.ReadLine();

        Random random = new Random();
        bool PlayAgain = true;
        string player;
        string computer;
        string answer;

        while (PlayAgain)
        {
            player = "";
            computer = "";
            answer = "";

            while (player != "ROCK" && player != "PAPER" && player != "SCISSORS")
            {
                Console.Write("Enter Rock,Paper or Scissors:");
                player = Console.ReadLine();
                player = player.ToUpper();
            }

            switch (random.Next(1, 4))
            {
                case 1:
                computer = "ROCK";
                break;

                case 2:
                computer = "PAPER";
                break;

                case 3:
                computer = "SCISSORS";
                break;
            }


            Console.WriteLine("Player: " + player);
            Console.WriteLine("Computer: " + computer);

            switch (player)
            {
                case "ROCK":
                    if (computer == "ROCK")
                    {
                        Console.WriteLine("It's a Draw!!!");
                    }
                    else if (computer == "PAPER")
                    {
                        Console.WriteLine("You Lose!");
                    }
                    else
                    {
                        Console.WriteLine("You Won!");
                    }
                    break;

                case "PAPER":
                    if (computer == "ROCK")
                    {
                        Console.WriteLine("You Won!");
                    }
                    else if (computer == "PAPER")
                    {
                        Console.WriteLine("It's a Draw!!!");
                    }
                    else
                    {
                        Console.WriteLine("You Lose!");
                    }
                    break;

                case "SCISSORS":
                    if (computer == "ROCK")
                    {
                        Console.WriteLine("You Lose!");
                    }
                    else if (computer == "PAPER")
                    {
                        Console.WriteLine("You Win!");
                    }
                    else
                    {
                        Console.WriteLine("It's a Draw!!!");
                    }
                    break;
            }

            Console.WriteLine("Do you want to play again? (Y/N)");
            answer = Console.ReadLine();
            answer = answer.ToUpper();

            if (answer == "Y")
            {
                PlayAgain = true;
            }
            else
            {
                PlayAgain = false;
            }
        }

        Console.Write("Thanks for playing! " + name);

        Console.ReadLine();
    }
}


