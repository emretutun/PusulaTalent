using System;

class Program
{
    static void Main()
    {
        foreach (var xml in XmlData.AllXmls)
        {
            string result = XmlPeopleFilter.FilterPeopleFromXml(xml);
            Console.WriteLine(result);
        }
    }
}
