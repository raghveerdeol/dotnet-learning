﻿// #1 the ourAnimals array will store the following: 
string animalSpecies = "";
string animalID = "";
string animalAge = "";
string animalPhysicalDescription = "";
string animalPersonalityDescription = "";
string animalNickname = "";
string suggestedDonation = "";

// #2 variables that support data entry
int maxPets = 8;
string? readResult;
string menuSelection = "";
decimal decimalDonation = 0.00m;
// #3 array used to store runtime data, there is no persisted data
string[,] ourAnimals = new string[maxPets, 7];

// #4 create sample data ourAnimals array entries
for (int i = 0; i < maxPets; i++)
{
    switch (i)
    {
        case 0:
            animalSpecies = "dog";
            animalID = "d1";
            animalAge = "2";
            animalPhysicalDescription = "medium sized cream colored female golden retriever weighing about 45 pounds. housebroken.";
            animalPersonalityDescription = "loves to have her belly rubbed and likes to chase her tail. gives lots of kisses.";
            animalNickname = "lola";
            suggestedDonation = "25,99";
            break;

        case 1:
            animalSpecies = "dog";
            animalID = "d2";
            animalAge = "9";
            animalPhysicalDescription = "large reddish-brown male golden retriever weighing about 85 pounds. housebroken.";
            animalPersonalityDescription = "loves to have his ears rubbed when he greets you at the door, or at any time! loves to lean-in and give doggy hugs.";
            animalNickname = "gus";
            suggestedDonation = "50,00";
            break;
        
        case 2:
            animalSpecies = "cat";
            animalID = "c3";
            animalAge = "1";
            animalPhysicalDescription = "small white female weighing about 8 pounds. litter box trained.";
            animalPersonalityDescription = "friendly";
            animalNickname = "snow";
            suggestedDonation = "35,50";
            break;

        case 3:
            animalSpecies = "cat";
            animalID = "c4";
            animalAge = "3";
            animalPhysicalDescription = "Medium sized, long hair, yellow, female, about 10 pounds. Uses litter box.";
            animalPersonalityDescription = "A people loving cat that likes to sit on your lap.";
            animalNickname = "Lion";
            suggestedDonation = "";
            break;
        
        default:
            animalSpecies = "";
            animalID = "";
            animalAge = "";
            animalPhysicalDescription = "";
            animalPersonalityDescription = "";
            animalNickname = "";
            suggestedDonation = "";
            break;

    }

    if(!decimal.TryParse(suggestedDonation, out decimalDonation))
    {
        decimalDonation = 45.00m; //default value
    }

    ourAnimals[i, 0] = "ID #: " + animalID;
    ourAnimals[i, 1] = "Species: " + animalSpecies;
    ourAnimals[i, 2] = "Age: " + animalAge;
    ourAnimals[i, 3] = "Nickname: " + animalNickname;
    ourAnimals[i, 4] = "Physical description: " + animalPhysicalDescription;
    ourAnimals[i, 5] = "Personality: " + animalPersonalityDescription;
    ourAnimals[i, 6] = $"Suggested Donation: {decimalDonation:C2}";
    
}

// #5 display the top-level menu options
do
{
    // NOTE: the Console.Clear method is throwing an exception in debug sessions
    Console.Clear();

    Console.WriteLine("Welcome to the Contoso PetFriends app. Your main menu options are:");
    Console.WriteLine(" 1. List all of our current pet information");
    Console.WriteLine(" 2. Display all dogs with a specified characteristic");
    Console.WriteLine();
    Console.WriteLine("Enter your selection number (or type Exit to exit the program)");

    readResult = Console.ReadLine();
    if (readResult != null)
    {
        menuSelection = readResult.ToLower();
    }

    // use switch-case to process the selected menu option
    switch (menuSelection)
    {
        case "1":
            // list all pet info
            for (int i = 0; i < maxPets; i++)
            {
                if (ourAnimals[i, 0] != "ID #: ")
                {
                    Console.WriteLine();
                    for (int j = 0; j < 7; j++)
                    {
                        Console.WriteLine(ourAnimals[i, j]);
                    }
                }
            }
            Console.WriteLine("\n\rPress the Enter key to continue");
            readResult = Console.ReadLine();

            break;

        case "2":
            // Store the search terms in an array and sort the terms alphabetically
            string[] dogCharacteristics = [];
            string[] seachingIcons = {". ", ".. ", "... "};
            bool noMatchDog = true;    
            readResult = "";
            do
            {
                // Users need to provide search terms separated by commas
                Console.WriteLine($"\nEnter desired dog characteristics to search for separated by commas.");
                readResult = Console.ReadLine();
                if(readResult != null && readResult.Trim() != "")
                {
                    string[] readResultArray = readResult.ToLower().Trim().Split(",");
                    Array.Resize(ref dogCharacteristics, readResultArray.Length);
                    dogCharacteristics = readResultArray;
                }

            } while (dogCharacteristics.Length == 0);

            //Iterate through the search terms to search each dog's description
            // Search the combined description for a term match
            // Output each dog's description where there's one or more terms matched
            for (int i = 0; i < maxPets; i++)
            {
                if (ourAnimals[i, 1].Contains("dog"))
                {
                    bool findTerm = false;
                    string dogDescription = ourAnimals[i, 4] + "\n" + ourAnimals[i, 5];
                    foreach (string searchedTerm in dogCharacteristics)
                    {

                        if (searchedTerm != null && searchedTerm.Trim() != "")
                        {
                            Console.WriteLine($"searching our dog {ourAnimals[i, 3]} for {searchedTerm}");
                            for (int k = 0; k < seachingIcons.Length; k++)
                            {
                                string baseSearch = "Searching";
                                if (k == 0)
                                {
                                    Console.Write($"{baseSearch}{seachingIcons[k]}");
                                }
                                else
                                {
                                    Console.Write($"{seachingIcons[k]}");
                                }
                                Thread.Sleep(1000);
                                Console.SetCursorPosition(baseSearch.Length, Console.CursorTop);
                            }
                            Console.SetCursorPosition(0, Console.CursorTop);

                            if (dogDescription.Contains(searchedTerm.Trim()))
                            {
                                Console.Write($"Our dog {ourAnimals[i, 3]} is a {searchedTerm} match!\n");
                                findTerm = true;
                            }
                            else
                            {
                                //clear searching line
                                Console.SetCursorPosition(0, Console.CursorTop);
                                Console.Write(Enumerable.Repeat(' ', Console.BufferWidth).ToArray());
                                Console.SetCursorPosition(0, Console.CursorTop);
                            }
                        }
                    }
                    if (findTerm)
                    {
                        noMatchDog = false;
                        Console.WriteLine($"\n{dogDescription}\n");
                    }
                }

            }
            // If no dogs were a match for any of the users provided search terms, output a no dogs matched message.
            if (noMatchDog)
            {
                Console.WriteLine("None of our dogs are a match found for: ");
            }

            Console.WriteLine("Press the Enter key to continue.");
            readResult = Console.ReadLine();
            break; 

        default:
            break;
    }

} while (menuSelection != "exit");