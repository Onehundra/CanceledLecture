using System;
using System.ComponentModel;
using System.Transactions;

namespace CanceledLecture
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            double baseSalary;
            /*for (int i = 0; i < employees.Count; i++)
            {
                Console.WriteLine(employees[i]);
            }
            Console.WriteLine();

            foreach(Employee e  in employees)
            {
                Console.WriteLine(e);
            }

            Console.WriteLine($"{name}'s salary is {baseSalary}");
            Console.WriteLine("Is she/he a senior?(yes/no)");
            string isSenior = Console.ReadLine();
            double seniorSalary = baseSalary * 1.1;
            if (isSenior == "yes")
            {
                Console.WriteLine($"Since {name} is a senior he earns {seniorSalary}");
            }*/

            List<Employee> employees = new List<Employee>();
            bool running = true;
            while (running)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("[1] Add employee");
                Console.WriteLine("[2] Show employees");
                Console.WriteLine("[3] Exit");
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Add employee: ");
                        name = Console.ReadLine();

                        Console.Clear();
                        Console.WriteLine("Enter base salary");
                        baseSalary =double.Parse(Console.ReadLine());

                        Employee newEmp = new Employee(name,baseSalary);
                        employees.Add(newEmp);

                        Console.Clear();
                        Console.WriteLine($"{newEmp.Name} was added to the list");
                        Console.WriteLine("Press enter to continue");
                        Console.ReadKey();
                        Console.Clear();
                        
                        break;

                    case 2:
                        foreach (Employee e in employees)
                            Console.WriteLine($"{e.Name}. Salary {e.BaseSalary}");
                    break;

                    case 3:
                        Console.WriteLine("Quittingggggg");
                        running = false;
                        
                        break;
                }
            }
            


        }
    }
}
