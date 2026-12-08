using EmployeeManagementSystem.DataBase;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Views;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;

namespace EmployeeManagementSystem.Presenters
{
    public class DepartmentPresenter
    {
        private readonly IDepartmentView _view;
        private readonly DepartmentRepository _repository;

        public DepartmentPresenter(IDepartmentView view)
        {
            _view = view;

            DBConnection db = new DBConnection();
            _repository = new DepartmentRepository(db);

            _view.NewRequested += OnNewRequested;
            _view.SaveRequested += OnSaveRequested;
            _view.DeleteRequested += OnDeleteRequested;
            _view.CancelRequested += OnCancelRequested;

            LoadDepartments();
        }

        private void LoadDepartments()
        {
            try
            {
                _view.ShowDepartments(_repository.GetAll());
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("Could not load departments: " + ex.Message);
            }
        }

        private void RefreshAll()
        {
            _view.ClearForm();
            LoadDepartments();
        }

        private void OnCancelRequested(object sender, EventArgs e)
        {
            _view.ClearForm();
        }

        private Department BuildDepartment()
        {
            return new Department(
                _view.DepartmentId,
                _view.DepartmentName.Trim(),
                string.IsNullOrWhiteSpace(_view.DepartmentDescription) ? null : _view.DepartmentDescription.Trim(),
                _view.DepartmentIsActive);
        }

        private void OnNewRequested(object sender, EventArgs e)
        {
            if (_view.DepartmentId != 0)
            {
                _view.ShowMessage("A department is selected. Press Cancel to enter a new one, or Save to modify it.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_view.DepartmentName))
            {
                _view.ShowMessage("The department name is required.");
                return;
            }

            try
            {
                Department department = BuildDepartment();

                if (_repository.Exists(department.Name))
                {
                    _view.ShowMessage("A department with that name already exists.");
                    return;
                }

                _repository.Insert(department);
                _view.ShowMessage("Department created successfully.");
                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred: " + ex.Message);
            }
        }

        private void OnSaveRequested(object sender, EventArgs e)
        {
            if (_view.DepartmentId == 0)
            {
                _view.ShowMessage("Select a department from the list first. To add a new one, use New.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_view.DepartmentName))
            {
                _view.ShowMessage("The department name is required.");
                return;
            }

            if (!_view.Confirm("Are you sure you want to modify this department?"))
                return;

            try
            {
                if (_repository.Update(BuildDepartment()))
                    _view.ShowMessage("Department updated successfully.");
                else
                    _view.ShowMessage("Department not found.");

                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred: " + ex.Message);
            }
        }

        private void OnDeleteRequested(object sender, EventArgs e)
        {
            if (_view.DepartmentId == 0)
            {
                _view.ShowMessage("Select a department first.");
                return;
            }

            if (!_view.Confirm("Are you sure you want to delete this department?"))
                return;

            try
            {
                if (_repository.Delete(_view.DepartmentId))
                {
                    _view.ShowMessage("Department deleted successfully.");
                    RefreshAll();
                }
                else
                {
                    _view.ShowMessage("Department not found.");
                }
            }
            catch (SqlException)
            {
                _view.ShowMessage("It cannot be deleted because it has employees assigned.");
            }
        }
    }
}