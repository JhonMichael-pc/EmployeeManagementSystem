using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.DataBase
{
    public class DepartmentRepository
    {
        private readonly DBConnection _db;

        public DepartmentRepository(DBConnection db)
        {
            _db = db;
        }

        public List<Department> GetAll()
        {
            List<Department> list = new List<Department>();
            string sql = "SELECT id, name, description, is_active FROM Department ORDER BY name";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Department
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Department d)
        {
            string sql = @"INSERT INTO Department (name, description, is_active)
                           VALUES (@name, @description, @isActive);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", d.Name);
                cmd.Parameters.AddWithValue("@description", (object)d.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isActive", d.IsActive);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Update(Department d)
        {
            string sql = @"UPDATE Department SET name = @name,
                           description = @description, is_active = @isActive WHERE id = @id";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", d.Id);
                cmd.Parameters.AddWithValue("@name", d.Name);
                cmd.Parameters.AddWithValue("@description", (object)d.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isActive", d.IsActive);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string sql = "DELETE FROM Department WHERE id = @id";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Exists(string name)
        {
            string sql = "SELECT COUNT(*) FROM Department WHERE name = @name";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@name", name);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
