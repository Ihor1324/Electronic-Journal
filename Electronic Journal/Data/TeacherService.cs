using Microsoft.Data.SqlClient;
using Electronic_Journal.Models;
using System.Collections.Generic;

namespace Electronic_Journal.Data
{
    internal class TeacherService
    {
        public static List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT teacher_id, first_name, last_name, is_active
                    FROM Teacher
                    WHERE is_active = 1     
                    ORDER BY last_name, first_name";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Teacher teacher = new Teacher
                        {
                            TeacherId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        };

                        teachers.Add(teacher);
                    }
                }
            }

            return teachers;
        }
        public static List<Teacher> GetArchivedTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT teacher_id, first_name, last_name, is_active
            FROM Teacher
            WHERE is_active = 0
            ORDER BY last_name, first_name";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Teacher teacher = new Teacher
                        {
                            TeacherId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3)
                        };

                        teachers.Add(teacher);
                    }
                }
            }

            return teachers;
        }
        public static void DeactivateTeacher(int teacherId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string teacherQuery = @"
                    UPDATE Teacher
                    SET is_active = 0
                    WHERE teacher_id = @TeacherId";

                        using (SqlCommand command = new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@TeacherId", teacherId);
                            command.ExecuteNonQuery();
                        }

                        string accountQuery = @"
                    UPDATE UserAccount
                    SET is_active = 0
                    WHERE teacher_id = @TeacherId
                    AND user_role = 'Teacher'";

                        using (SqlCommand command = new SqlCommand(accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@TeacherId", teacherId);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public static void RestoreTeacher(int teacherId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string teacherQuery = @"
                    UPDATE Teacher
                    SET is_active = 1
                    WHERE teacher_id = @TeacherId";

                        using (SqlCommand command = new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Викладача не знайдено.");
                        }

                        string accountQuery = @"
                    UPDATE UserAccount
                    SET is_active = 1
                    WHERE teacher_id = @TeacherId
                    AND user_role = 'Teacher'";

                        using (SqlCommand command = new SqlCommand(accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Обліковий запис викладача не знайдено.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public static void CreateTeacherWithAccount(
    string firstName,
    string lastName,
    string username,
    string password)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Перевірка унікальності логіна
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM UserAccount
                    WHERE username = @Username";

                        using (SqlCommand command = new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Username", username);

                            if ((int)command.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        // Створення викладача
                        string teacherQuery = @"
                    INSERT INTO Teacher (first_name, last_name)
                    OUTPUT INSERTED.teacher_id
                    VALUES (@FirstName, @LastName)";

                        int teacherId;

                        using (SqlCommand command = new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FirstName", firstName);
                            command.Parameters.AddWithValue("@LastName", lastName);

                            teacherId = (int)command.ExecuteScalar();
                        }

                        // Хешування пароля
                        string passwordHash = PasswordHasher.HashPassword(password);

                        // Створення облікового запису
                        string accountQuery = @"
                    INSERT INTO UserAccount
                    (username, password_hash, user_role, teacher_id, student_id, is_active)
                    VALUES
                    (@Username, @PasswordHash, 'Teacher', @TeacherId, NULL, 1)";

                        using (SqlCommand command = new SqlCommand(accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public static Teacher GetTeacherById(int teacherId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT teacher_id, first_name, last_name, is_active
            FROM Teacher
            WHERE teacher_id = @TeacherId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Teacher
                            {
                                TeacherId = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                IsActive = reader.GetBoolean(3)
                            };
                        }
                    }
                }
            }

            throw new Exception("Викладача не знайдено.");
        }
        public static string GetTeacherUsername(int teacherId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT username
            FROM UserAccount
            WHERE teacher_id = @TeacherId
            AND user_role = 'Teacher'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                        return result.ToString();

                    throw new Exception("Обліковий запис викладача не знайдено.");
                }
            }
        }
        public static void UpdateTeacher(
    int teacherId,
    string firstName,
    string lastName,
    string username,
    string newPassword)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Перевірка унікальності логіна
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM UserAccount
                    WHERE username = @Username
                    AND NOT (teacher_id = @TeacherId AND user_role = 'Teacher')";

                        using (SqlCommand command = new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            if ((int)command.ExecuteScalar() > 0)
                                throw new Exception("Такий логін уже використовується.");
                        }

                        // Оновлення особистих даних
                        string teacherQuery = @"
                    UPDATE Teacher
                    SET first_name = @FirstName,
                        last_name = @LastName
                    WHERE teacher_id = @TeacherId";

                        using (SqlCommand command = new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FirstName", firstName);
                            command.Parameters.AddWithValue("@LastName", lastName);
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Викладача не знайдено.");
                        }

                        // Оновлення логіна
                        string accountQuery = @"
                    UPDATE UserAccount
                    SET username = @Username
                    WHERE teacher_id = @TeacherId
                    AND user_role = 'Teacher'";

                        using (SqlCommand command = new SqlCommand(accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@TeacherId", teacherId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Обліковий запис викладача не знайдено.");
                        }

                        // Зміна пароля, якщо введено новий
                        if (!string.IsNullOrWhiteSpace(newPassword))
                        {
                            string passwordHash = PasswordHasher.HashPassword(newPassword);

                            string passwordQuery = @"
                        UPDATE UserAccount
                        SET password_hash = @PasswordHash
                        WHERE teacher_id = @TeacherId
                        AND user_role = 'Teacher'";

                            using (SqlCommand command = new SqlCommand(passwordQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                                command.Parameters.AddWithValue("@TeacherId", teacherId);
                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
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
