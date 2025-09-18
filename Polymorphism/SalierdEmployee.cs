using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class SalierdEmployee : Employee
    {
        public double BasicSalary { get; set; }
        public double Transportation { get; set; }

        public double Housing { get; set; }
        public override double GetSalary()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            return BasicSalary + Transportation + Housing;
        }

        public double GetSalary( double bonus )
        {
            return GetSalary() + bonus;
        }
    }
}
