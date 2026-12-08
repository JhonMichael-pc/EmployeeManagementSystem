using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Views
{
    public interface IEmployeeView
    {
        int EmployeeId { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        string Phone { get; set; }
        string Email { get; set; }
        DateTime HireDate { get; set; }
        decimal Salary { get; set; }
        string Status { get; set; }
        int? SelectedDepartmentId { get; set; }
        int? SelectedPositionId { get; set; }
        int? SelectedSupervisorId { get; set; }
        string SearchText { get; }
        int? FilterDepartmentId { get; }

        void ShowEmployees(List<Employee> employees);
        void LoadDepartments(List<Department> departments);
        void LoadPositions(List<Position> positions);
        void LoadSupervisors(List<Employee> supervisors);
        void ShowMessage(string message);
        bool Confirm(string message);
        void ClearForm();

        event EventHandler SaveRequested;
        event EventHandler CancelRequested;
        event EventHandler DeleteRequested;
        event EventHandler NewRequested;
        event EventHandler FilterChanged;
        event EventHandler SearchChanged;
    }
}