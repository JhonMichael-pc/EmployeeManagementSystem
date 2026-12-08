
using System;

namespace EmployeeManagementSystem.Models
{
    public class Employee : Person
    {
        public int DepartmentId { get; set; }
        public int PositionId { get; set; }
        public int? SupervisorId { get; set; }

        public DateTime HireDate { get; set; }
        public decimal Salary { get; set; }
        public string Status { get; set; } = "Active";

        public string DepartmentName { get; set; } = "";
        public string PositionTitle { get; set; } = "";

        public Employee()
        {
            HireDate = DateTime.Now;
            Status = "Active";
        }

        public Employee(int id, string firstName, string lastName,
                        string email, string phone, int departmentId,
                        int positionId, DateTime hireDate,
                        decimal salary, string status)
            : base(id, firstName, lastName, email, phone)
        {
            DepartmentId = departmentId;
            PositionId = positionId;
            HireDate = hireDate;
            Salary = salary;
            Status = status;
        }

        public override string GetDescription()
        {
            return GetFullName() + " - " + PositionTitle
                + " (" + DepartmentName + ")";
        }

        public decimal CalculateAnnualSalary()
        {
            return Salary * 12;
        }

        public decimal CalculateMonthlySalary(decimal bono)
        {
            return (Salary * 12) + bono;
        }

        public override string ToString()
        {
            return GetFullName();
        }

        public string DisplayName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
