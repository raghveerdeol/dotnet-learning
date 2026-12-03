string[] words = {"racecar" ,"talented", "deified", "tent", "tenet"};

Console.WriteLine("Is it a palindrome?");
foreach (string word in words) 
{
    Console.WriteLine($"{word}: {IsPalindrome(word)}");
}

bool IsPalindrome(string word)
{
    bool result = true;
    for (int i = 0; i < word.Length; i++)
    {
        if (word[i] != word[word.Length - i - 1])
        {
            result = false;
        }
    }
    return result;
}