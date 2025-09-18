using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism
{
    internal abstract class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public double salary { get; set; }

        public abstract double GetSalary();

    }
}
