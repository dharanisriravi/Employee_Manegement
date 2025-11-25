using System;
using System.Collections.Generic;
using System.Linq;

namespace Employee_Management_System
{
    
    class Employee
    {
        public int EmpId { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }

        public override string ToString()
        {
            return $"{EmpId} : NAME: {Name} DEPT: {Department} SALARY: {Salary} EXP: {Experience} years";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            List<Employee> employeesList = new List<Employee>()
            {
                new Employee{ EmpId=1,  Name="Dharani",   Department="IT", Salary=65000, Experience=6 },
                new Employee{ EmpId=2,  Name="Keerthana", Department="Testing",   Salary=48000, Experience=4 },
                new Employee{ EmpId=3,  Name="Sreeja",    Department="Finance",   Salary=72000, Experience=8 },
                new Employee{ EmpId=4,  Name="Kesavika", Department="HR",        Salary=55000, Experience=5 },
                new Employee{ EmpId=5,  Name="Surya",     Department="IT", Salary=80000, Experience=10 },
                new Employee{ EmpId=6,  Name="Karan",     Department="Testing",   Salary=35000, Experience=2 },
                new Employee{ EmpId=7,  Name="Pavithra",  Department="Finance",   Salary=90000, Experience=12 },
                new Employee{ EmpId=8,  Name="Arun", Department="HR",        Salary=45000, Experience=3 },
                new Employee{ EmpId=9,  Name="Harini",    Department="Developer", Salary=50000, Experience=5 },
                new Employee{ EmpId=10, Name="Prakash",   Department="IT",   Salary=53000, Experience=7 }
            };

            

            Console.WriteLine("\n ALL EMPLOYEES ");
            employeesList.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");



            var highSalary = employeesList.Where(e => e.Salary > 50000).ToList();
            var itEmployees = employeesList.Where(e => e.Department == "IT").ToList();  // As required in question
            var experienced = employeesList.Where(e => e.Experience > 5).ToList();
            var nameStartsWithA = employeesList.Where(e => e.Name.StartsWith("A")).ToList();

            Console.WriteLine("\n Employees with Salary > 50,000 ");
            highSalary.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Employees in IT Department (As per question) =====");
            itEmployees.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Employees with Experience > 5 years");
            experienced.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Employees whose name starts with 'A' ");
            nameStartsWithA.ForEach(e => Console.WriteLine(e));

            

            var sortByName = employeesList.OrderBy(e => e.Name).ToList();
            var sortBySalary = employeesList.OrderByDescending(e => e.Salary).ToList();
            var sortByExperience = employeesList.OrderBy(e => e.Experience).ToList();
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Sort the Name from (A–Z) ");
            sortByName.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Sort the Salary from (High  TO Low) ");
            sortBySalary.ForEach(e => Console.WriteLine(e));
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n Sort the Experience from (Low TO High) ");
            sortByExperience.ForEach(e => Console.WriteLine(e));

            
            var promotionList = employeesList.Where(e => e.Experience >= 7).ToList();
            Console.WriteLine("\n-----------------------------------------------");


            Console.WriteLine("\n PROMOTION LIST (Experience ≥ 7 years)");
            promotionList.ForEach(e => Console.WriteLine(e));

            Console.ReadLine();
        }
    }
}
