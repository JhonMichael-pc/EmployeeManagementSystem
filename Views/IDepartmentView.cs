using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Views
{
    public interface IDepartmentView
    {
        int DepartmentId { get; set; }
        string DepartmentName { get; set; }
        string DepartmentDescription { get; set; }
        bool DepartmentIsActive { get; set; }

        void ShowDepartments(List<Department> departments);
        void ShowMessage(string message);
        void ClearForm();
        bool Confirm(string message);

        event EventHandler NewRequested;
        event EventHandler SaveRequested;
        event EventHandler DeleteRequested;
        event EventHandler CancelRequested;
    }
}