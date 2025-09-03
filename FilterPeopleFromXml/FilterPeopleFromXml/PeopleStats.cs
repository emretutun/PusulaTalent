using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilterPeopleFromXml
{
    public class PeopleStats
    {
        public List<string> Names { get; set; } = new List<string>();
        public int TotalSalary { get; set; } = 0;
        public int AverageSalary { get; set; } = 0;
        public int MaxSalary { get; set; } = 0;
        public int Count { get; set; } = 0;
    }
}
