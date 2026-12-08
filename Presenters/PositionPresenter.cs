using EmployeeManagementSystem.DataBase;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Views;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;

namespace EmployeeManagementSystem.Presenters
{
    public class PositionPresenter
    {
        private readonly IPositionView _view;
        private readonly PositionRepository _repository;

        public PositionPresenter(IPositionView view)
        {
            _view = view;

            DBConnection db = new DBConnection();
            _repository = new PositionRepository(db);

            _view.NewRequested += OnNewRequested;
            _view.SaveRequested += OnSaveRequested;
            _view.DeleteRequested += OnDeleteRequested;
            _view.CancelRequested += OnCancelRequested;

            LoadPositions();
        }

        private void LoadPositions()
        {
            try
            {
                _view.ShowPositions(_repository.GetAll());
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("Could not load positions: " + ex.Message);
            }
        }

        private void RefreshAll()
        {
            _view.ClearForm();
            LoadPositions();
        }

        private void OnCancelRequested(object sender, EventArgs e)
        {
            _view.ClearForm();
        }

        private Position BuildPosition()
        {
            return new Position(
                _view.PositionId,
                _view.PositionTitle.Trim(),
                string.IsNullOrWhiteSpace(_view.PositionDescription) ? null : _view.PositionDescription.Trim(),
                _view.PositionIsActive);
        }

        private void OnNewRequested(object sender, EventArgs e)
        {
            if (_view.PositionId != 0)
            {
                _view.ShowMessage("A position is selected. Press Cancel to enter a new one, or Save to modify it.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_view.PositionTitle))
            {
                _view.ShowMessage("The position title is required.");
                return;
            }

            try
            {
                Position position = BuildPosition();

                if (_repository.Exists(position.Title))
                {
                    _view.ShowMessage("A position with that title already exists.");
                    return;
                }

                _repository.Insert(position);
                _view.ShowMessage("Position created successfully.");
                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred: " + ex.Message);
            }
        }

        private void OnSaveRequested(object sender, EventArgs e)
        {
            if (_view.PositionId == 0)
            {
                _view.ShowMessage("Select a position from the list first. To add a new one, use New.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_view.PositionTitle))
            {
                _view.ShowMessage("The position title is required.");
                return;
            }

            if (!_view.Confirm("Are you sure you want to modify this position?"))
                return;

            try
            {
                if (_repository.Update(BuildPosition()))
                    _view.ShowMessage("Position updated successfully.");
                else
                    _view.ShowMessage("Position not found.");

                RefreshAll();
            }
            catch (SqlException ex)
            {
                _view.ShowMessage("A database error occurred: " + ex.Message);
            }
        }

        private void OnDeleteRequested(object sender, EventArgs e)
        {
            if (_view.PositionId == 0)
            {
                _view.ShowMessage("Select a position first.");
                return;
            }

            if (!_view.Confirm("Are you sure you want to delete this position?"))
                return;

            try
            {
                if (_repository.Delete(_view.PositionId))
                {
                    _view.ShowMessage("Position deleted successfully.");
                    RefreshAll();
                }
                else
                {
                    _view.ShowMessage("Position not found.");
                }
            }
            catch (SqlException)
            {
                _view.ShowMessage("It cannot be deleted because it has employees assigned.");
            }
        }
    }
}