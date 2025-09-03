using System;

class Program
{
    static void Main()
    {
        foreach (var words in WordData.AllWords)
        {
            string result = LongestVowelSubsequence.LongestVowelSubsequenceAsJson(words);
            Console.WriteLine(result);
        }
    }
}
