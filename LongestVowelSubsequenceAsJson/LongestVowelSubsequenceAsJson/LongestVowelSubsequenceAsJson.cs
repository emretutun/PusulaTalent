using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;
using LongestVowelSubsequenceAsJson;

/*Açıklama
Bir kelime listesi veriliyor. Her kelimenin ardışık sesli harflerinden oluşan en uzun alt diziyi bulun ve
JSON formatında kelime ile birlikte alt diziyi ve uzunluğunu döndürün*/

public static class LongestVowelSubsequence
{
    
    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        
        if (words == null || words.Count == 0)
            return JsonSerializer.Serialize(new List<VowelResult>());

        List<VowelResult> results = new List<VowelResult>();

        foreach (var word in words)
        {
            results.Add(ProcessWord(word)); 
        }

        return JsonSerializer.Serialize(results); 
    }

    
    private static VowelResult ProcessWord(string word)
    {
        string bestSeq = "";    
        string currentSeq = ""; 

        foreach (char c in word.ToLower()) 
        {
            if (VowelHelper.Vowels.Contains(c))
            {
                currentSeq += c;              
                if (currentSeq.Length > bestSeq.Length)
                    bestSeq = currentSeq;    
            }
            else
            {
                currentSeq = "";              
            }
        }

        return new VowelResult
        {
            word = word,
            sequence = bestSeq,
            length = bestSeq.Length
        };
    }
}