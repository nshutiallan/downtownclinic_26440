using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace downtownclinic_26440
{
    public static class DatabaseHelper
    {
        private static readonly string connectionString =
            @"Data Source=ALLAN;Initial Catalog=DOWNTOWNDB_26440;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=30";

        public static string ConnectionString => connectionString;

        public static DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = new(connectionString);
            using SqlCommand cmd = new(query, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            SqlDataAdapter adapter = new(cmd);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();
            using SqlCommand cmd = new(query, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using SqlConnection conn = new(connectionString);
            conn.Open();
            using SqlCommand cmd = new(query, conn);
            if (parameters != null) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
