class Program
{
    static void Main()
    {
        Console.WriteLine(EmployeeFilter.FilterEmployees(EmployeeData.Employees1));
        Console.WriteLine(EmployeeFilter.FilterEmployees(EmployeeData.Employees2));
        Console.WriteLine(EmployeeFilter.FilterEmployees(EmployeeData.Employees3));
        Console.WriteLine(EmployeeFilter.FilterEmployees(EmployeeData.Employees4));
        Console.WriteLine(EmployeeFilter.FilterEmployees(EmployeeData.Employees5));
    }
}
