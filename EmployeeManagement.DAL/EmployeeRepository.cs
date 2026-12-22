using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using EmployeeManagement.Models;
using Microsoft.Data.SqlClient;

namespace EmployeeManagement.DAL
{
    public class EmployeeRepository
    {
        private string _connectionString;

        public EmployeeRepository(string connectionString) 
        {
            _connectionString = connectionString;
        }

        public int InsertEmployee(Employee employee)
        {
            using var con = new SqlConnection(_connectionString);

            string query = @"INSERT INTO EmployeeMaster
                (Code, Name, Phone, Gender, Email, Role, Address, DOB, Salary)
                VALUES
                (@Code, @Name, @Phone, @Gender, @Email,@Role, @Address, @DOB, @Salary)";

            using var cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Code", employee.Code);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Phone", employee.Phone);
            cmd.Parameters.AddWithValue("@Gender", employee.Gender);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Role", employee.Role);
            cmd.Parameters.AddWithValue("@Address",(object?)employee.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOB", employee.DOB!);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary!);

            con.Open();

            return cmd.ExecuteNonQuery();
        }
    }
}

