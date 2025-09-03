using System.Collections.Generic;

public static class WordData
{
    public static readonly List<string> Words1 = new List<string> { "aeiou", "bcd", "aaa" };
    public static readonly List<string> Words2 = new List<string> { "miscellaneous", "queue", "sky", "cooperative" };
    public static readonly List<string> Words3 = new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" };
    public static readonly List<string> Words4 = new List<string> { "algorithm", "education", "idea", "strength" };
    public static readonly List<string> Words5 = new List<string> { };

    
    public static readonly List<List<string>> AllWords = new List<List<string>> { Words1, Words2, Words3, Words4, Words5 };
}
