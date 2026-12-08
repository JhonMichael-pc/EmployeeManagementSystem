using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagementSystem.Models
{
    public class Position
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }

        public Position()
        {
            IsActive = true;
        }

        public Position(int id, string title, string description, bool isActive)
        {
            Id = id;
            Title = title;
            Description = description;
            IsActive = isActive;
        }

        public override string ToString()
        {
            return Title;
        }
    }
}
