Console.WriteLine("Enter the sentence you want to reverse: ");
string sentence = "";
do
{
    sentence = Console.ReadLine();
} while (sentence.Trim() == "");

Console.WriteLine(ReverseSentence(sentence.Trim()));

string ReverseSentence(string input)
{
    string result = "";
    string[] words = input.Split(" ");
    foreach (string word in words)
    {
        result += ReverseWord(word) + " ";
    }
    return result.Trim();
}

string ReverseWord(string word)
{
    string reversedWord = "";
    for(int i = word.Length - 1; i >= 0; i--)
    {
        reversedWord += word[i];
    }
    return reversedWord;
}