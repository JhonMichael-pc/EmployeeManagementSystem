using System;
using System.Collections.Generic;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Views
{
    public interface IPositionView
    {
        int PositionId { get; set; }
        string PositionTitle { get; set; }
        string PositionDescription { get; set; }
        bool PositionIsActive { get; set; }

        void ShowPositions(List<Position> positions);
        void ShowMessage(string message);
        void ClearForm();
        bool Confirm(string message);

        event EventHandler NewRequested;
        event EventHandler SaveRequested;
        event EventHandler DeleteRequested;
        event EventHandler CancelRequested;
    }
}