using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;
using FilterPeopleFromXml;

/*
 Açıklama
Verilen XML verisi içinde Person bilgileri (Name, Age, Department, Salary, HireDate) bulunmaktadır.
XML’i parse ederek şu kriterlere uyan kişileri bul:
- Yaşı 30’dan büyük
- Departmanı “IT”
- Maaşı 5000’den fazla
- İşe giriş tarihi 2019’dan önce
Bu kişilerin:
- İsimlerini alfabetik sırada
- Toplam maaşını
- Ortalama maaşını
- En yüksek maaşını
- Toplam kişi sayısını
JSON formatında döndür*/

public static class XmlPeopleFilter
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        
        if (string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(new PeopleStats());

       
        XDocument doc = XDocument.Parse(xmlData);

        
        var people = doc.Descendants("Person")
                        .Select(p => new
                        {
                            Name = (string)p.Element("Name")!,
                            Age = (int)p.Element("Age")!,
                            Department = (string)p.Element("Department")!,
                            Salary = (int)p.Element("Salary")!,
                            HireDate = DateTime.Parse((string)p.Element("HireDate")!)
                        })
                        
                        .Where(p => p.Age > 30 && p.Department == "IT" && p.Salary > 5000 && p.HireDate.Year < 2019)
                        .ToList();

        
        PeopleStats stats = new PeopleStats();

        if (people.Any())
        {
            stats.Names = people.Select(p => p.Name).OrderBy(n => n).ToList();
            stats.TotalSalary = people.Sum(p => p.Salary);
            stats.MaxSalary = people.Max(p => p.Salary);
            stats.Count = people.Count;
            stats.AverageSalary = stats.TotalSalary / stats.Count;
        }

        return JsonSerializer.Serialize(stats);
    }
}
