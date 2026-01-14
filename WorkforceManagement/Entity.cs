using System.Collections.Generic;

namespace WorkforceManagement.Entities
{
    #region Domain Models

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public List<string> Skills { get; set; }
    }

    public class Project
    {
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public string ProjectName { get; set; }
    }

    #endregion

    #region Data Transfer Objects (DTOs)

    public class DepartmentHeadcountDto
    {
        public string Department { get; set; }
        public int Count { get; set; }
    }

    public class ProjectAllocationDto
    {
        public string EmployeeName { get; set; }
        public string ProjectName { get; set; }
    }

    public class DepartmentTopEarnersDto
    {
        public string Department { get; set; }
        public List<Employee> TopEmployees { get; set; }
    }

    #endregion
}