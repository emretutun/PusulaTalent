using System;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        
        foreach (var test in ArrayData.AllTests)
        {
            string result = MaxIncreasingSubArray.MaxIncreasingSubarrayAsJson(test);
            Console.WriteLine(result);
        }
    }
}
