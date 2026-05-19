using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core.Services
{
    public class DBCustomerService : ICustomerService
    {
        private readonly string _connectionString;

        public DBCustomerService(string connectionString)
        {
            _connectionString = connectionString;
        }

        void ICustomerService.Add(Customer customer)
        {
            customer.Id = "C_" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string str = @"INSERT INTO Customer(Id, Name, Email, Phone, Address)
                       VALUES(@Id, @Name, @Email, @Phone, @Address)";

                SqlCommand cmd = new SqlCommand(str, conn);

                cmd.Parameters.AddWithValue("@Id", customer.Id);
                cmd.Parameters.AddWithValue("@Name", customer.FullName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", customer.Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", customer.Address ?? (object)DBNull.Value);

                int rows = cmd.ExecuteNonQuery();

                if (rows <= 0)
                {
                    throw new Exception("Failed to add customer!");
                }
            }
        }

        void ICustomerService.Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Customer WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                int rows = cmd.ExecuteNonQuery();

                if (rows <= 0)
                {
                    throw new Exception("Customer not found!");
                }
            }
        }

        List<Customer> ICustomerService.GetAll()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT Id, Name, Email, Phone, Address FROM Customer";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer
                    {
                        Id = reader["Id"].ToString(),
                        FullName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader["Name"].ToString(),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader["Email"].ToString(),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader["Phone"].ToString(),
                        Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader["Address"].ToString()
                    };

                    customers.Add(customer);
                }
            }

            return customers;
        }

        Customer ICustomerService.GetById(string id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT Id, Name, Email, Phone, Address FROM Customer WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Customer
                    {
                        Id = reader["Id"].ToString(),
                        FullName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader["Name"].ToString(),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader["Email"].ToString(),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader["Phone"].ToString(),
                        Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader["Address"].ToString()
                    };
                }

                return null;
            }
        }

        List<Customer> ICustomerService.Search(string query)
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"SELECT Id, Name, Email, Phone, Address 
                              FROM Customer 
                              WHERE Name LIKE @Query 
                                 OR Email LIKE @Query 
                                 OR Phone LIKE @Query";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Query", "%" + query + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer
                    {
                        Id = reader["Id"].ToString(),
                        FullName = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader["Name"].ToString(),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader["Email"].ToString(),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader["Phone"].ToString(),
                        Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader["Address"].ToString()
                    };

                    customers.Add(customer);
                }
            }

            return customers;
        }

        void ICustomerService.Update(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string sql = @"
                UPDATE Customer 
                SET Name = @Name,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address
                WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@Id", customer.Id);
                cmd.Parameters.AddWithValue("@Name", customer.FullName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", customer.Email ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Address", customer.Address ?? (object)DBNull.Value);

                int rows = cmd.ExecuteNonQuery();

                if (rows <= 0)
                {
                    throw new Exception("Update failed! Customer not found.");
                }
            }
        }
    }
}