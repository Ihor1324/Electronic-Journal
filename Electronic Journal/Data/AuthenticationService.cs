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
        public static void UpdateAdminAccount(
    int userId,
    string username,
    string? newPassword)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username
                      AND user_id <> @userId;";

                        using (SqlCommand command =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if ((int)command.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        string query = string.IsNullOrEmpty(newPassword)
                            ? @"UPDATE dbo.UserAccount
                        SET username = @username
                        WHERE user_id = @userId AND user_role = 'Admin';"
                            : @"UPDATE dbo.UserAccount
                        SET username = @username,
                            password_hash = @passwordHash
                        WHERE user_id = @userId AND user_role = 'Admin';";

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if (!string.IsNullOrEmpty(newPassword))
                            {
                                string hash = PasswordHasher.HashPassword(newPassword);

                                command.Parameters.Add("@passwordHash",
                                    System.Data.SqlDbType.NVarChar, 512).Value = hash;
                            }

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception("Обліковий запис адміністратора не знайдено.");

                            transaction.Commit();
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public static void UpdateTeacherAccount(
    int userId,
    string username,
    string? newPassword)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username
                      AND user_id <> @userId;";

                        using (SqlCommand command =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if ((int)command.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        string query = string.IsNullOrEmpty(newPassword)
                            ? @"UPDATE dbo.UserAccount
                        SET username = @username
                        WHERE user_id = @userId AND user_role = 'Teacher';"
                            : @"UPDATE dbo.UserAccount
                        SET username = @username,
                            password_hash = @passwordHash
                        WHERE user_id = @userId AND user_role = 'Teacher';";

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if (!string.IsNullOrEmpty(newPassword))
                            {
                                string hash = PasswordHasher.HashPassword(newPassword);

                                command.Parameters.Add("@passwordHash",
                                    System.Data.SqlDbType.NVarChar, 512).Value = hash;
                            }

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception("Обліковий запис викладача не знайдено.");

                            transaction.Commit();
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public static void UpdateStudentAccount(
    int userId,
    string username,
    string? newPassword)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username
                      AND user_id <> @userId;";

                        using (SqlCommand command =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if ((int)command.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        string query = string.IsNullOrWhiteSpace(newPassword)
                            ? @"UPDATE dbo.UserAccount
                        SET username = @username
                        WHERE user_id = @userId AND user_role = 'Student';"
                            : @"UPDATE dbo.UserAccount
                        SET username = @username,
                            password_hash = @passwordHash
                        WHERE user_id = @userId AND user_role = 'Student';";

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@username",
                                System.Data.SqlDbType.NVarChar, 50).Value = username;

                            command.Parameters.Add("@userId",
                                System.Data.SqlDbType.Int).Value = userId;

                            if (!string.IsNullOrWhiteSpace(newPassword))
                            {
                                string hash = PasswordHasher.HashPassword(newPassword);

                                command.Parameters.Add("@passwordHash",
                                    System.Data.SqlDbType.NVarChar, 512).Value = hash;
                            }

                            if (command.ExecuteNonQuery() != 1)
                                throw new Exception("Обліковий запис студента не знайдено.");

                            transaction.Commit();
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
