using System.Collections.Generic;

public class EmployeeStats
{
    public List<string> Names { get; set; } = new List<string>();
    public decimal TotalSalary { get; set; } = 0;
    public decimal AverageSalary { get; set; } = 0;
    public decimal MinSalary { get; set; } = 0;
    public decimal MaxSalary { get; set; } = 0;
    public int Count { get; set; } = 0;
}
