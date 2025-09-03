using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

/*Açıklama
Statik bir tuple üzerinde şu filtreleme ve hesaplamaları yapın:
-Yaşı 25 ile 40 arasında (dahil)
- Departmanı IT veya Finance
- Maaşı 5000 ile 9000 arasında (dahil)
- İşe giriş tarihi 2017’den sonra
Filtre sonrası:
-İsimleri uzunluklarına göre azalan, ardından alfabetik olarak sıralayın
- Toplam maaş, ortalama maaş, en düşük maaş, en yüksek maaş, toplam çalışan sayısı
hesaplayın
Sonuç JSON olarak döndürülmelidi*/

public static class EmployeeFilter
{
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
            return JsonSerializer.Serialize(new EmployeeStats());

        var filtered = employees
            .Where(e => e.Age >= 25 && e.Age <= 40)
            .Where(e => e.Department == "IT" || e.Department == "Finance")
            .Where(e => e.Salary >= 5000 && e.Salary <= 9000)
            .Where(e => e.HireDate.Year > 2017)
            .ToList();

        EmployeeStats stats = new EmployeeStats();

        if (filtered.Any())
        {
            stats.Names = filtered
                .Select(e => e.Name)
                .OrderByDescending(n => n.Length)
                .ThenBy(n => n)
                .ToList();

            stats.TotalSalary = filtered.Sum(e => e.Salary);
            stats.MinSalary = filtered.Min(e => e.Salary);
            stats.MaxSalary = filtered.Max(e => e.Salary);
            stats.Count = filtered.Count;
            stats.AverageSalary = Math.Round(stats.TotalSalary / stats.Count, 2);
        }

        return JsonSerializer.Serialize(stats);
    }
}
