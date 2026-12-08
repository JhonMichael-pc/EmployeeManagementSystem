using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.DataBase
{
    public class PositionRepository
    {
        private readonly DBConnection _db;

        public PositionRepository(DBConnection db)
        {
            _db = db;
        }

        public List<Position> GetAll()
        {
            List<Position> list = new List<Position>();
            string sql = "SELECT id, title, description, is_active FROM [Position] ORDER BY title";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Position
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        });
                    }
                }
            }
            return list;
        }

        public int Insert(Position p)
        {
            string sql = @"INSERT INTO [Position] (title, description, is_active)
                           VALUES (@title, @description, @isActive);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@title", p.Title);
                cmd.Parameters.AddWithValue("@description", (object)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isActive", p.IsActive);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Update(Position p)
        {
            string sql = @"UPDATE [Position] SET title = @title,
                           description = @description, is_active = @isActive WHERE id = @id";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.Parameters.AddWithValue("@title", p.Title);
                cmd.Parameters.AddWithValue("@description", (object)p.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@isActive", p.IsActive);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            string sql = "DELETE FROM [Position] WHERE id = @id";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Exists(string title)
        {
            string sql = "SELECT COUNT(*) FROM [Position] WHERE title = @title";
            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@title", title);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
