using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace App.Core.Services
{
    public class DBProductService : IProductService
    {
        private readonly string _connectionString;

        public DBProductService(string consString)
        {
            _connectionString = consString;
        }

        // ADD PRODUCT
        Product IProductService.Add(Product product)
        {
            product.Id = "P_" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO Product
                                (Id, Name, Category, Price, Stock, Status)
                                VALUES
                                (@Id, @Name, @Category, @Price, @Stock, @Status)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", product.Id);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Category", product.Category.ToString());
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);
                cmd.Parameters.AddWithValue("@Status", product.Status.ToString());

                int rows = cmd.ExecuteNonQuery();

                return rows > 0 ? product : null;
            }
        }

        // DELETE PRODUCT
        bool IProductService.Delete(string id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Product WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                int rows = cmd.ExecuteNonQuery();

                return rows > 0;
            }
        }

        // GET ALL PRODUCTS
        List<Product> IProductService.GetAll()
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Product";

                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Product p = new Product();

                    p.Id = reader["Id"].ToString();
                    p.Name = reader["Name"].ToString();

                    p.Category =
                        Enum.TryParse<ProductCategoryEnum>(
                            reader["Category"].ToString(),
                            out var cat)
                        ? cat
                        : ProductCategoryEnum.Electronics;

                    p.Price = Convert.ToDecimal(reader["Price"]);
                    p.Stock = Convert.ToInt32(reader["Stock"]);

                    p.Status =
                        Enum.TryParse<ProductStatusEnum>(
                            reader["Status"].ToString(),
                            out var statusEnum)
                        ? statusEnum
                        : ProductStatusEnum.Active;

                    products.Add(p);
                }
            }

            return products;
        }

        // GET PRODUCT BY ID
        Product IProductService.GetById(string id)
        {
            Product product = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Product WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    product = new Product();

                    product.Id = reader["Id"].ToString();
                    product.Name = reader["Name"].ToString();

                    product.Category =
                        Enum.TryParse<ProductCategoryEnum>(
                            reader["Category"].ToString(),
                            out var cat)
                        ? cat
                        : ProductCategoryEnum.Electronics;

                    product.Price = Convert.ToDecimal(reader["Price"]);
                    product.Stock = Convert.ToInt32(reader["Stock"]);

                    product.Status =
                        Enum.TryParse<ProductStatusEnum>(
                            reader["Status"].ToString(),
                            out var statusEnum)
                        ? statusEnum
                        : ProductStatusEnum.Active;
                }
            }

            return product;
        }

        // SEARCH PRODUCTS
        List<Product> IProductService.Search(
            string text,
            ProductCategoryEnum? category,
            ProductStatusEnum? status)
        {
            List<Product> products = new List<Product>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Product WHERE 1=1";

                if (!string.IsNullOrWhiteSpace(text))
                    query += " AND Name LIKE @Text";

                if (category != null)
                    query += " AND Category = @Category";

                if (status != null)
                    query += " AND Status = @Status";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrWhiteSpace(text))
                    cmd.Parameters.AddWithValue("@Text", "%" + text.Trim() + "%");

                if (category != null)
                    cmd.Parameters.AddWithValue("@Category", category.ToString());

                if (status != null)
                    cmd.Parameters.AddWithValue("@Status", status.ToString());

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Product p = new Product();

                    p.Id = reader["Id"].ToString();
                    p.Name = reader["Name"].ToString();

                    p.Category =
                        Enum.TryParse<ProductCategoryEnum>(
                            reader["Category"].ToString(),
                            out var cat)
                        ? cat
                        : ProductCategoryEnum.Electronics;

                    p.Price = Convert.ToDecimal(reader["Price"]);
                    p.Stock = Convert.ToInt32(reader["Stock"]);

                    p.Status =
                        Enum.TryParse<ProductStatusEnum>(
                            reader["Status"].ToString(),
                            out var statusEnum)
                        ? statusEnum
                        : ProductStatusEnum.Active;

                    products.Add(p);
                }
            }

            return products;
        }

        // UPDATE PRODUCT
        bool IProductService.Update(Product product)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"UPDATE Product
                                 SET
                                    Name = @Name,
                                    Category = @Category,
                                    Price = @Price,
                                    Stock = @Stock,
                                    Status = @Status
                                 WHERE Id = @Id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Id", product.Id);
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Category", product.Category.ToString());
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);
                cmd.Parameters.AddWithValue("@Status", product.Status.ToString());

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }
    }
}