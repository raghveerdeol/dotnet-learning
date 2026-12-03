Random random = new Random();

Console.WriteLine("Would you like to play? (Y/N)");
if (ShouldPlay()) 
{
    PlayGame();
}

void PlayGame() 
{
    bool play = true;

    while (play) 
    {
        int target = random.Next(1, 6);
        int roll = random.Next(1, 6);
        Console.WriteLine($"Roll a number greater than {target} to win!");
        Console.WriteLine($"You rolled a {roll}");
        Console.WriteLine(WinOrLose(roll, target));
        Console.WriteLine("\nPlay again? (Y/N)");

        play = ShouldPlay();
    }
}

bool ShouldPlay()
{
    string result = "";
    do
    {
        if (result != "")
        {
            Console.WriteLine("Please enter a valid input!");
        }
        result = Console.ReadLine();
        result = result.ToLower().Trim();
    } while (result == "" || (result != "y" && result != "n" ));
    return result == "y" ? true : false;
}

string WinOrLose(int roll, int target)
{
    return roll > target ? "You win!" : "You lose!";
}