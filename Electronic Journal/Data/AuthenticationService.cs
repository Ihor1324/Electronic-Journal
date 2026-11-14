using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using Electronic_Journal.Models;

namespace Electronic_Journal.Data
{
    public static class AuthenticationService
    {
        public static bool CreateAdmin(string username, string password)
        {
            if (AdminExists())
                return false;

            string passwordHash = PasswordHasher.HashPassword(password);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO dbo.UserAccount
                (username, password_hash, user_role, student_id, teacher_id)
            VALUES
                (@username, @passwordHash, 'Admin', NULL, NULL)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@username", System.Data.SqlDbType.NVarChar, 50).Value = username;
                    command.Parameters.Add("@passwordHash", System.Data.SqlDbType.NVarChar, 512).Value = passwordHash;

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        public static bool AdminExists()
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE user_role = 'Admin'
                    AND is_active = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    int count = (int)command.ExecuteScalar();

                    return count > 0;
                }
            }
        }
        public static AuthenticatedUser? Authenticate(string username, string password)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT user_id, username, password_hash, user_role,
                   student_id, teacher_id
            FROM dbo.UserAccount
            WHERE username = @username
              AND is_active = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@username",
                        System.Data.SqlDbType.NVarChar, 50).Value = username;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        string storedHash = reader.GetString(
                            reader.GetOrdinal("password_hash"));

                        if (!PasswordHasher.VerifyPassword(password, storedHash))
                            return null;

                        return new AuthenticatedUser
                        {
                            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),

                            Username = reader.GetString(
                                reader.GetOrdinal("username")),

                            Role = reader.GetString(
                                reader.GetOrdinal("user_role")),

                            StudentId = reader.IsDBNull(
                                reader.GetOrdinal("student_id"))
                                ? null
                                : reader.GetInt32(reader.GetOrdinal("student_id")),

                            TeacherId = reader.IsDBNull(
                                reader.GetOrdinal("teacher_id"))
                                ? null
                                : reader.GetInt32(reader.GetOrdinal("teacher_id"))
                        };
                    }
                }
            }
        }
    }
}
