using EmployeeManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeManagementSystem.DataBase
{
    public class EmployeeRepository
    {
        private readonly DBConnection _db;

        private const string BaseSelect = @"
           SELECT e.id, e.fullname, e.lastname, e.phone, e.email,
           e.hiredate, e.salary, e.status,
           e.department_id, e.position_id, e.supervisor_id,
           d.name AS department_name,
           p.title AS position_title
           FROM Employee e
           INNER JOIN Department d ON e.department_id = d.id
           INNER JOIN [Position] p ON e.position_id = p.id";

        public EmployeeRepository(DBConnection db)
        {
            _db = db;
        }

        private Employee MapEmployee(SqlDataReader reader)
        {

            Employee e = new Employee();
            e.Id = reader.GetInt32(0);
            e.FirstName = reader.GetString(1);
            e.LastName = reader.GetString(2);
            e.Phone = reader.GetString(3);
            e.Email = reader.IsDBNull(4) ? null : reader.GetString(4);
            e.HireDate = reader.GetDateTime(5);
            e.Salary = reader.GetDecimal(6);
            e.Status = reader.GetString(7);
            e.DepartmentId = reader.GetInt32(8);
            e.PositionId = reader.GetInt32(9);
            e.SupervisorId = reader.IsDBNull(10) ? (int?)null : reader.GetInt32(10);
            e.DepartmentName = reader.GetString(11);
            e.PositionTitle = reader.GetString(12);
            return e;
        }

        public List<Employee> GetAll()
        {
            List<Employee> list = new List<Employee>();
            string sql = BaseSelect + " ORDER BY e.lastname, e.fullname";

            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapEmployee(reader));
                    }
                }
            }
            return list;
        }

        public List<Employee> GetAll(int departmentId)
        {
            List<Employee> list = new List<Employee>();
            string sql = BaseSelect + " WHERE e.department_id = @departmentId ORDER BY e.lastname, e.fullname";

            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@departmentId", departmentId);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapEmployee(reader));
                    }
                }
            }
            return list;
        }


        public int Insert(Employee e)
        {
            string sql = @"INSERT INTO Employee
                             (fullname, lastname, phone, email, hiredate, salary, status,
                              department_id, position_id, supervisor_id)
                           VALUES
                             (@fullname, @lastname, @phone, @email, @hiredate, @salary, @status,
                              @departmentId, @positionId, @supervisorId);
                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, e);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }


        public bool Update(Employee e)
        {
            string sql = @"UPDATE Employee
                           SET fullname = @fullname, lastname = @lastname, phone = @phone,
                               email = @email, hiredate = @hiredate, salary = @salary,
                               status = @status, department_id = @departmentId,
                               position_id = @positionId, supervisor_id = @supervisorId
                           WHERE id = @id";

            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                AddParameters(cmd, e);
                cmd.Parameters.AddWithValue("@id", e.Id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }

        }

        public bool Delete(int id)
        {
            string sql = "DELETE FROM Employee WHERE id = @id";

            using (SqlConnection conn = _db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }


        private void AddParameters(SqlCommand cmd, Employee e)
        {
            cmd.Parameters.AddWithValue("@fullname", e.FirstName);
            cmd.Parameters.AddWithValue("@lastname", e.LastName);
            cmd.Parameters.AddWithValue("@phone", e.Phone);
            cmd.Parameters.AddWithValue("@email", (object)e.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hiredate", e.HireDate);
            cmd.Parameters.AddWithValue("@salary", e.Salary);
            cmd.Parameters.AddWithValue("@status", e.Status);
            cmd.Parameters.AddWithValue("@departmentId", e.DepartmentId);
            cmd.Parameters.AddWithValue("@positionId", e.PositionId);
            cmd.Parameters.AddWithValue("@supervisorId", e.SupervisorId.HasValue ? (object)e.SupervisorId.Value : DBNull.Value);
        }


    }

}

