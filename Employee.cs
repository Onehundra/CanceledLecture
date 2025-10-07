using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanceledLecture
{
    public class Employee
    {
        public string Name {  get; set; }
        public double BaseSalary { get; set; }

        public Employee(string name, double baseSalary)
        {
            Name = name;
            BaseSalary = baseSalary;
        }

        public double CalculateSalary()
        {
            return BaseSalary;
        }
    }

   
}
