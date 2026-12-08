using EmployeeManagementSystem.DataBase;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Views;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text.RegularExpressions;
using System.Linq;


namespace EmployeeManagementSystem.Presenters
{
    public class EmployeePresenter
    {
        private readonly IEmployeeView _view;
        private readonly EmployeeRepository _employeeRepository;
        private readonly DepartmentRepository _departmentRepository;
        private readonly PositionRepository _positionRepository;

        public EmployeePresenter(IEmployeeView view)
        {
            _view = view;

            DBConnection db = new DBConnection();
            _employeeRepository = new EmployeeRepository(db);
            _departmentRepository = new DepartmentRepository(db);
            _positionRepository = new PositionRepository(db);

            _view.NewRequested += OnNewRequested;       
            _view.SaveRequested += OnSaveRequested;     
            _view.DeleteRequested += OnDeleteRequested;
            _view.CancelRequested += OnCancelRequested;
            _view.FilterChanged += OnFilterChanged;
            _view.SearchChanged += OnFilterChanged;
            LoadCombos();
            LoadEmployees();
        }

        private void LoadCombos()
        {
            try
            {
                _view.LoadDepartments(_departmentRepository.GetAll());
                _view.LoadPositions(_positionRepository.GetAll());
                _view.LoadSupervisors(_employeeRepository.GetAll());
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("Could not load the lists: " + ex.Message);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                List<Employee> employees;

                if (_view.FilterDepartmentId.HasValue)
                    employees = _employeeRepository.GetAll(_view.FilterDepartmentId.Value);
                else
                    employees = _employeeRepository.GetAll();

                string text = (_view.SearchText ?? "").Trim().ToLower();

                if (text.Length > 0)
                {
                    employees = employees.Where(emp =>
                        emp.FirstName.ToLower().Contains(text) ||
                        emp.LastName.ToLower().Contains(text) ||
                        emp.DepartmentName.ToLower().Contains(text) ||
                        emp.PositionTitle.ToLower().Contains(text)).ToList();
                }

                _view.ShowEmployees(employees);
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("Could not load employees: " + ex.Message);
            }
        }
        private void OnFilterChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void OnCancelRequested(object sender, EventArgs e)
        {
            _view.ClearForm();
        }

        private string Validate()
        {
            if (string.IsNullOrWhiteSpace(_view.FirstName))
                return "The first name is required.";

            if (string.IsNullOrWhiteSpace(_view.LastName))
                return "The last name is required.";

            if (string.IsNullOrWhiteSpace(_view.Phone))
                return "The phone is required.";

            if (!Regex.IsMatch(_view.Phone.Trim(), @"^[0-9+\-\s]{7,15}$"))
                return "The phone must have 7 to 15 characters (numbers, +, - and spaces only).";

            if (!string.IsNullOrWhiteSpace(_view.Email) &&
                !Regex.IsMatch(_view.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "The email format is not valid.";

            if (_view.Salary <= 0)
                return "The salary must be greater than zero.";

            if (_view.HireDate.Date > DateTime.Today)
                return "The hire date cannot be in the future.";

            if (!_view.SelectedDepartmentId.HasValue)
                return "Select a department.";

            if (!_view.SelectedPositionId.HasValue)
                return "Select a position.";

            if (_view.EmployeeId != 0 &&
                _view.SelectedSupervisorId.HasValue &&
                _view.SelectedSupervisorId.Value == _view.EmployeeId)
                return "An employee cannot be their own supervisor.";

            return null;
        }

        private Employee BuildEmployee()
        {
            Employee employee = new Employee();
            employee.Id = _view.EmployeeId;
            employee.FirstName = _view.FirstName.Trim();
            employee.LastName = _view.LastName.Trim();
            employee.Phone = _view.Phone.Trim();
            employee.Email = string.IsNullOrWhiteSpace(_view.Email) ? null : _view.Email.Trim();
            employee.HireDate = _view.HireDate.Date;
            employee.Salary = _view.Salary;
            employee.Status = _view.Status;
            employee.DepartmentId = _view.SelectedDepartmentId.Value;
            employee.PositionId = _view.SelectedPositionId.Value;
            employee.SupervisorId = _view.SelectedSupervisorId;
            return employee;
        }

        private void RefreshAll()
        {
            _view.ClearForm();
            LoadEmployees();
            _view.LoadSupervisors(_employeeRepository.GetAll());
        }

        private void OnNewRequested(object sender, EventArgs e)
        {
            if (_view.EmployeeId != 0)
            {
                _view.ShowMessage("An employee is selected. Press Cancel to enter a new one, or Save to modify it.");
                return;
            }

            string error = Validate();
            if (error != null)
            {
                _view.ShowMessage(error);
                return;
            }

            try
            {
                _employeeRepository.Insert(BuildEmployee());
                _view.ShowMessage("Employee created successfully.");
                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred while creating the employee: " + ex.Message);
            }
        }

        private void OnSaveRequested(object sender, EventArgs e)
        {
            if (_view.EmployeeId == 0)
            {
                _view.ShowMessage("Select an employee from the list first. To add a new one, use New.");
                return;
            }

            string error = Validate();
            if (error != null)
            {
                _view.ShowMessage(error);
                return;
            }

            if (!_view.Confirm("Are you sure you want to modify this employee?"))
                return;

            try
            {
                if (_employeeRepository.Update(BuildEmployee()))
                    _view.ShowMessage("Employee updated successfully.");
                else
                    _view.ShowMessage("Employee not found.");

                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred while updating the employee: " + ex.Message);
            }
        }

        private void OnDeleteRequested(object sender, EventArgs e)
        {
            if (_view.EmployeeId == 0)
            {
                _view.ShowMessage("Select an employee first.");
                return;
            }

            if (!_view.Confirm("Are you sure you want to delete this employee?"))
                return;

            try
            {
                if (_employeeRepository.Delete(_view.EmployeeId))
                {
                    _view.ShowMessage("Employee deleted successfully.");
                    RefreshAll();
                }
                else
                {
                    _view.ShowMessage("Employee not found.");
                }
            }
            catch (SqlException)
            {
                _view.ShowMessage("It cannot be deleted because other employees have this employee as supervisor.");
            }
        }
    }
}