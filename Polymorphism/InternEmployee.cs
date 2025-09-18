using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal class InternEmployee : Employee
    {
        public override double GetSalary()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            return 1500; // Fixed stipend for interns
        }
    }
}
