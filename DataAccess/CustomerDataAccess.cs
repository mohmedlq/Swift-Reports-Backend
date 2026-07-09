using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using DTOs; 

namespace DataAccess
{
    public class CustomerDataAccess
    {

        static string _connectionString = ClsConnectionstring.connectionString;

        public static int AddCustomer(CustomerDTO customer)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_AddCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", customer.LastName);

                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(customer.Email) ? (object)DBNull.Value : customer.Email);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(customer.Phone) ? (object)DBNull.Value : customer.Phone);

                    conn.Open();

                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        return insertedID;
                    }
                    return -1;
                }
            }
        }

        public static bool UpdateCustomer(CustomerDTO customer)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_UpdateCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                    cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", customer.LastName);

                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(customer.Email) ? (object)DBNull.Value : customer.Email);
                    cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(customer.Phone) ? (object)DBNull.Value : customer.Phone);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return (rowsAffected > 0);
                }
            }
        }
        public static bool DeleteCustomer(int customerID)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_DeleteCustomer", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return (rowsAffected > 0);
                }
            }
        }

        public static CustomerDTO GetCustomerById(int customerID)
        {
            CustomerDTO customer = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetCustomerById", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            customer = new CustomerDTO(
                                (int)reader["CustomerID"],
                                reader["FirstName"].ToString(),
                                reader["LastName"].ToString(),
                                reader["Email"] != DBNull.Value ? reader["Email"].ToString() : string.Empty,
                                reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : string.Empty,
                                (DateTime)reader["CreatedAt"]
                            );
                        }
                    }
                }
            }
            return customer;
        }

        public static List<CustomerDTO> GetAllCustomers()
        {
            var customersList = new List<CustomerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_GetAllCustomers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customersList.Add(new CustomerDTO(
                                (int)reader["CustomerID"],
                                reader["FirstName"].ToString(),
                                reader["LastName"].ToString(),
                                reader["Email"] != DBNull.Value ? reader["Email"].ToString() : string.Empty,
                                reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : string.Empty,
                                (DateTime)reader["CreatedAt"]
                            ));
                        }
                    }
                }
            }
            return customersList;
        }

        public static List<CustomerDTO> SearchCustomers(string searchKeyword)
        {
            var customersList = new List<CustomerDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_SearchCustomers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Keyword", searchKeyword);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            customersList.Add(new CustomerDTO(
                                (int)reader["CustomerID"],
                                reader["FirstName"].ToString(),
                                reader["LastName"].ToString(),
                                reader["Email"] != DBNull.Value ? reader["Email"].ToString() : string.Empty,
                                reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : string.Empty,
                                (DateTime)reader["CreatedAt"]
                            ));
                        }
                    }
                }
            }
            return customersList;
        }
    }
}