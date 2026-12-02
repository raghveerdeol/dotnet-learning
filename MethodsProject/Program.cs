DisplayRandomNumbers();

void DisplayRandomNumbers()
{
    Random random = new Random();
    Console.WriteLine("List of random numbers: ");
    for (int i = 0; i < 5; i++)
    {
        int randomNumber = random.Next(1, 100);
        Console.WriteLine(randomNumber);
    }
}