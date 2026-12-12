using System;
using System.Data;
using Microsoft.Data.SqlClient;

public class AuthRepository
{
    private readonly string connectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

    public void CreateUser(string username, string password)
    {
        byte[] salt = PasswordHelper.GenerateSalt();
        byte[] hash = PasswordHelper.HashPassword(password, salt);

        using SqlConnection conn =
            new SqlConnection(connectionString);

        string query = @"INSERT INTO dbo.Users
                         (Username, Salt, Hash)
                         VALUES (@Username, @Salt, @Hash)";

        using SqlCommand cmd = new SqlCommand(query, conn);

        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;
        cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
        cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public bool ValidateLogin(string username, string password)
    {
        using SqlConnection conn =
            new SqlConnection(connectionString);

        string query = @"SELECT Salt, Hash
                         FROM dbo.Users
                         WHERE Username = @Username";

        using SqlCommand cmd = new SqlCommand(query, conn);

        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username;

        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            return false;
        }

        byte[] salt = (byte[])reader["Salt"];
        byte[] hash = (byte[])reader["Hash"];

        return PasswordHelper.VerifyPassword(
            password, salt, hash);
    }
}