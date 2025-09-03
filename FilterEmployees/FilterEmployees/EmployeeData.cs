using System;
using System.Collections.Generic;

public static class EmployeeData
{
    public static List<(string, int, string, decimal, DateTime)> Employees1 =
        new List<(string, int, string, decimal, DateTime)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018,5,1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019,3,15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020,1,1))
        };

    public static List<(string, int, string, decimal, DateTime)> Employees2 =
        new List<(string, int, string, decimal, DateTime)>
        {
            ("Mehmet", 26, "Finance", 5000m, new DateTime(2021,7,1)),
            ("Zeynep", 39, "IT", 9000m, new DateTime(2018,11,20))
        };

    public static List<(string, int, string, decimal, DateTime)> Employees3 =
        new List<(string, int, string, decimal, DateTime)>
        {
            ("Burak", 41, "IT", 6000m, new DateTime(2018,6,1))
        };

    public static List<(string, int, string, decimal, DateTime)> Employees4 =
        new List<(string, int, string, decimal, DateTime)>
        {
            ("Canan",29,"Finance",8000m,new DateTime(2019,9,1)),
            ("Okan",35,"IT",7500m,new DateTime(2020,5,10))
        };

    public static List<(string, int, string, decimal, DateTime)> Employees5 =
        new List<(string, int, string, decimal, DateTime)>
        {
            ("Elif",27,"Finance",6500m,new DateTime(2017,12,31))
        };
}
