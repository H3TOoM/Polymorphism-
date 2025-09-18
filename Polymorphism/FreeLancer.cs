using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class FreeLancer : Employee
    {
        public double HourlyRate { get; set; }
        public int HoursWorked { get; set; }
        public override double GetSalary()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            return HourlyRate * HoursWorked;
        }
    }
}
