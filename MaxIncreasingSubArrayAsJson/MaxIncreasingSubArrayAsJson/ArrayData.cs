using System.Collections.Generic;

public static class ArrayData
{
    public static readonly List<int> Test1 = new List<int> { 1, 2, 3, 1, 2 };
    public static readonly List<int> Test2 = new List<int> { 2, 5, 4, 3, 2, 1 };
    public static readonly List<int> Test3 = new List<int> { 1, 2, 2, 3 };
    public static readonly List<int> Test4 = new List<int> { 1, 3, 5, 4, 7, 8, 2 };
    public static readonly List<int> Test5 = new List<int> { };

    
    public static readonly List<List<int>> AllTests = new List<List<int>> { Test1, Test2, Test3, Test4, Test5 };
}
