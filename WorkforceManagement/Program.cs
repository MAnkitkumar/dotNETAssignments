// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


using System;
using System.Collections.Generic;
using WorkforceManagement.Entities;
using WorkforceManagement.BLL;

namespace WorkforceManagement.App
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Setup Data (Simulating the database)
            var employees = GetDummyEmployees();
            var projects = GetDummyProjects();

            // 2. Initialize Service (Injecting the data)
            var service = new WorkforceService(employees, projects);

            // 3. Run Operations
            Console.WriteLine("--- HR Analytics: High Salary Employees ---");
            var richEmployees = service.GetSalaryReviewCandidates();
            foreach (var emp in richEmployees)
            {
                Console.WriteLine($"- {emp.Name}: {emp.Salary:C}");
            }

            Console.WriteLine("\n--- Management: Dept Headcount ---");
            var headcounts = service.GetDepartmentWiseHeadcount();
            foreach (var hc in headcounts)
            {
                Console.WriteLine($"- {hc.Department}: {hc.Count}");
            }

            // Keep console open
            Console.ReadKey();
        }

        #region Dummy Data Generation
        static List<Employee> GetDummyEmployees()
        {
            return new List<Employee>
            {
                new Employee { Id = 1, Name = "Alice", Department = "HR", Salary = 55000, Skills = new List<string> { "Recruiting" } },
                new Employee { Id = 2, Name = "Bob", Department = "IT", Salary = 80000, Skills = new List<string> { "C#", "SQL" } },
                new Employee { Id = 3, Name = "Charlie", Department = "IT", Salary = 90000, Skills = new List<string> { "C#", "Azure" } },
                new Employee { Id = 4, Name = "Diana", Department = "Marketing", Salary = 65000, Skills = new List<string> { "SEO" } }
            };
        }

        static List<Project> GetDummyProjects()
        {
            return new List<Project>
            {
                new Project { ProjectId = 101, EmployeeId = 2, ProjectName = "Migration" },
                new Project { ProjectId = 102, EmployeeId = 3, ProjectName = "Migration" }
            };
        }
        #endregion
    }
}