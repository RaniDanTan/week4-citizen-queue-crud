using System;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace Week4_CitizenQueue_Crud
{
    public static class AuthService
    {
        private static string ConnectionString =>
            @"Server=.\SQLEXPRESS;Database=Week4_CitizenQueue_Test;Trusted_Connection=True;TrustServerCertificate=True;";

        public static (byte[] Salt, byte[] Hash) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password, salt, 600_000, HashAlgorithmName.SHA256, 32);
            return (salt, hash);
        }

        public static void CreateUser(string username, string password)
        {
            var (salt, hash) = HashPassword(password);

            using var conn = new SqlConnection(ConnectionString);
            using var cmd = new SqlCommand(
                "INSERT INTO dbo.Users (Username, Salt, PasswordHash) VALUES (@Username, @Salt, @Hash)",
                conn);

            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
            cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static bool ValidateUser(string username, string password)
        {
            try
            {
                using var conn = new SqlConnection(ConnectionString);
                using var cmd = new SqlCommand(
                    "SELECT Salt, PasswordHash FROM dbo.Users WHERE Username = @Username",
                    conn);

                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    return false;

                byte[] salt = (byte[])reader["Salt"];
                byte[] expectedHash = (byte[])reader["PasswordHash"];

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password, salt, 600_000, HashAlgorithmName.SHA256, 32);

                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch (Exception ex)
            {
                AppLogger.Log("ERROR", $"Login check failed: {ex.Message}");
                return false;
            }
        }
    }
}