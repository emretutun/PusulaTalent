using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LongestVowelSubsequenceAsJson
{
    public class VowelResult
    {
        public string word { get; set; } = "";      
        public string sequence { get; set; } = "";  
        public int length { get; set; } = 0;        
    }

    // Sesli harfleri tanımlayan yardımcı sınıf
    public static class VowelHelper
    {
        public static readonly HashSet<char> Vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };
    }

}
