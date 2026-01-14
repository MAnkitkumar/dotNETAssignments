using System;
using System.Collections.Generic;
using System.Linq;
using WorkforceManagement.Entities;

namespace WorkforceManagement.BLL
{
    public class WorkforceService
    {
        private readonly List<Employee> _employees;
        private readonly List<Project> _projects;

        public WorkforceService(List<Employee> employees, List<Project> projects)
        {
            _employees = employees ?? new List<Employee>();
            _projects = projects ?? new List<Project>();
        }

        #region Section 1 – HR Analytics

        public List<Employee> GetSalaryReviewCandidates()
        {
            return _employees
                .Where(e => e.Salary > 60000)
                .ToList();
        }

        public List<string> GetEmployeeNameDirectory()
        {
            return _employees
                .Select(e => e.Name)
                .ToList();
        }

        public bool CheckHrDepartmentPresence()
        {
            return _employees
                .Any(e => e.Department.Equals("HR", StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region Section 2 – Management Insights

        public List<DepartmentHeadcountDto> GetDepartmentWiseHeadcount()
        {
            return _employees
                .GroupBy(e => e.Department)
                .Select(g => new DepartmentHeadcountDto
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();
        }

        public Employee GetHighestPaidEmployee()
        {
            return _employees
                .OrderByDescending(e => e.Salary)
                .FirstOrDefault();
        }

        public List<Employee> GetEmployeesSortedBySalaryAndName()
        {
            return _employees
                .OrderByDescending(e => e.Salary)
                .ThenBy(e => e.Name)
                .ToList();
        }

        #endregion

        #region Section 3 – Project & Skill Intelligence

        public List<ProjectAllocationDto> GetProjectAllocationReport()
        {
            return _employees
                .Join(_projects,
                      e => e.Id,
                      p => p.EmployeeId,
                      (e, p) => new ProjectAllocationDto
                      {
                          EmployeeName = e.Name,
                          ProjectName = p.ProjectName
                      })
                .ToList();
        }

        public List<Employee> GetUnassignedEmployees()
        {
            return _employees
                .Where(e => !_projects.Any(p => p.EmployeeId == e.Id))
                .ToList();
        }

        public List<string> GetOrganizationWideSkillInventory()
        {
            return _employees
                .SelectMany(e => e.Skills)
                .Distinct()
                .ToList();
        }

        #endregion

        #region Section 4 – Advanced Workforce Analytics

        public List<DepartmentTopEarnersDto> GetTopEarnersByDepartment()
        {
            return _employees
                .GroupBy(e => e.Department)
                .Select(g => new DepartmentTopEarnersDto
                {
                    Department = g.Key,
                    TopEmployees = g.OrderByDescending(e => e.Salary)
                                    .Take(3)
                                    .ToList()
                })
                .ToList();
        }

        public List<Employee> RemoveDuplicateEmployeeRecords()
        {
            return _employees
                .GroupBy(e => e.Id)
                .Select(g => g.First())
                .ToList();
        }

        public List<Employee> GetPaginatedEmployees(int pageNumber, int pageSize = 5)
        {
            return _employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        #endregion
    }
}