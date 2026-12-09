using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CitizenQueue_Crud
{
    static class Program
    {
        private const string TestUsername = "ana";
        private const string TestPassword = "pass123";
        private const string ConnectionString =
            "Server=.\\SQLEXPRESS;Database=Week4_CitizenQueue_Test;Trusted_Connection=True;TrustServerCertificate=True;";

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                EnsureUsersTableExists();

                if (!AuthService.ValidateUser(TestUsername, TestPassword))
                {
                    AuthService.CreateUser(TestUsername, TestPassword);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"User seed error: {ex.Message}");
            }

            using var login = new LoginForm();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Form1(login.UserName));
            }
        }

        private static void EnsureUsersTableExists()
        {
            const string createTableSql = @"
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Salt VARBINARY(16) NOT NULL,
        PasswordHash VARBINARY(32) NOT NULL
    );
END;";

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(createTableSql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}