using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;

public static class MaxIncreasingSubArray
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        //boş kontrol
        if (numbers == null || numbers.Count == 0)
        {
            return JsonSerializer.Serialize(new List<int>());
        }

        List<int> bestSubarray = new List<int>(); 
        int bestSum = int.MinValue; 

        List<int> current = new List<int>(); 
        current.Add(numbers[0]);

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                current.Add(numbers[i]);
            }
            else
            {
                
                int currentSum = current.Sum();
                if (currentSum > bestSum)
                {
                    bestSum = currentSum;
                    bestSubarray = new List<int>(current);
                }
                
                current.Clear();
                current.Add(numbers[i]);
            }
        }
    
        int lastSum = current.Sum();
        if (lastSum > bestSum)
        {
            bestSubarray = new List<int>(current);
        }

        return JsonSerializer.Serialize(bestSubarray);
    }
}
