using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using Electronic_Journal.Models;

namespace Electronic_Journal.Data
{
    internal class StudentService
    {
        public static List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                SELECT
                    s.student_id,
                    s.first_name,
                    s.last_name,
                    s.group_id,
                    g.group_name
                FROM dbo.Student s
                INNER JOIN dbo.[Group] g
                    ON s.group_id = g.group_id
                WHERE s.is_active = 1
                ORDER BY s.last_name, s.first_name";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Student student = new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            GroupId = reader.GetInt32(3),
                            GroupName = reader.GetString(4)
                        };

                        students.Add(student);
                    }
                }
            }

            return students;
        }
        public static List<Student> GetArchivedStudents()
        {
            List<Student> students = new List<Student>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                s.student_id,
                s.first_name,
                s.last_name,
                s.group_id,
                g.group_name
            FROM dbo.Student s
            INNER JOIN dbo.[Group] g
                ON s.group_id = g.group_id
            WHERE s.is_active = 0
            ORDER BY s.last_name, s.first_name";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            GroupId = reader.GetInt32(3),
                            GroupName = reader.GetString(4)
                        });
                    }
                }
            }

            return students;
        }
        public static List<string> GetAllGroups()
        {
            List<string> groups = new List<string>();

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT group_name
            FROM dbo.[Group]
            ORDER BY group_name";

                using (var command = new SqlCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(reader.GetString(0));
                    }
                }
            }

            return groups;
        }
        public static int GetGroupIdByName(string groupName)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT group_id
            FROM dbo.[Group]
            WHERE group_name = @groupName";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@groupName", groupName);

                    object? result = command.ExecuteScalar();

                    if (result == null)
                        throw new InvalidOperationException("Навчальну групу не знайдено.");

                    return Convert.ToInt32(result);
                }
            }
        }
        public static Student? GetStudentById(int studentId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                s.student_id,
                s.first_name,
                s.last_name,
                s.group_id,
                g.group_name
            FROM dbo.Student s
            INNER JOIN dbo.[Group] g
                ON s.group_id = g.group_id
            WHERE s.student_id = @studentId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@studentId", studentId);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            GroupId = reader.GetInt32(3),
                            GroupName = reader.GetString(4)
                        };
                    }
                }
            }
        }
        public static string? GetStudentUsername(int studentId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT username
            FROM dbo.UserAccount
            WHERE student_id = @studentId
              AND user_role = 'Student'";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@studentId", studentId);

                    return command.ExecuteScalar()?.ToString();
                }
            }
        }
        public static void CreateStudentWithAccount(
            string firstName,
            string lastName,
            int groupId,
            string username,
            string password)
         {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Перевірка унікальності логіна
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username";

                        using (var command = new SqlCommand(
                            checkQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", username);

                            int count = (int)command.ExecuteScalar();

                            if (count > 0)
                                throw new InvalidOperationException(
                                    "Користувач із таким логіном уже існує.");
                        }

                        // Створення студента
                        string studentQuery = @"
                    INSERT INTO dbo.Student
                        (first_name, last_name, group_id)
                    OUTPUT INSERTED.student_id
                    VALUES
                        (@firstName, @lastName, @groupId)";

                        int studentId;

                        using (var command = new SqlCommand(
                            studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@firstName", firstName);
                            command.Parameters.AddWithValue("@lastName", lastName);
                            command.Parameters.AddWithValue("@groupId", groupId);

                            studentId = (int)command.ExecuteScalar();
                        }

                        // Хешування пароля
                        string passwordHash = PasswordHasher.HashPassword(password);

                        // Створення облікового запису
                        string accountQuery = @"
                    INSERT INTO dbo.UserAccount
                        (username, password_hash, user_role, student_id, teacher_id, is_active)
                    VALUES
                        (@username, @passwordHash, 'Student', @studentId, NULL, 1)";

                        using (var command = new SqlCommand(
                            accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            command.Parameters.AddWithValue("@passwordHash", passwordHash);
                            command.Parameters.AddWithValue("@studentId", studentId);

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
        public static void UpdateStudent(
        int studentId,
        string firstName,
        string lastName,
        int groupId,
        string username,
        string? newPassword)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Перевірка унікальності логіна
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.UserAccount
                    WHERE username = @username
                      AND NOT (student_id = @studentId AND user_role = 'Student')";

                        using (var command = new SqlCommand(
                            checkQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            command.Parameters.AddWithValue("@studentId", studentId);

                            int count = (int)command.ExecuteScalar();

                            if (count > 0)
                                throw new InvalidOperationException(
                                    "Користувач із таким логіном уже існує.");
                        }

                        // Оновлення особистих даних студента
                        string studentQuery = @"
                    UPDATE dbo.Student
                    SET first_name = @firstName,
                        last_name = @lastName,
                        group_id = @groupId
                    WHERE student_id = @studentId";

                        using (var command = new SqlCommand(
                            studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@firstName", firstName);
                            command.Parameters.AddWithValue("@lastName", lastName);
                            command.Parameters.AddWithValue("@groupId", groupId);
                            command.Parameters.AddWithValue("@studentId", studentId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Студента не знайдено.");
                        }

                        // Оновлення логіна
                        string accountQuery = @"
                    UPDATE dbo.UserAccount
                    SET username = @username
                    WHERE student_id = @studentId
                      AND user_role = 'Student'";

                        using (var command = new SqlCommand(
                            accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@username", username);
                            command.Parameters.AddWithValue("@studentId", studentId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(
                                    "Обліковий запис студента не знайдено.");
                        }

                        // Оновлення пароля, якщо введено новий
                        if (!string.IsNullOrWhiteSpace(newPassword))
                        {
                            string passwordHash = PasswordHasher.HashPassword(newPassword);

                            string passwordQuery = @"
                        UPDATE dbo.UserAccount
                        SET password_hash = @passwordHash
                        WHERE student_id = @studentId
                          AND user_role = 'Student'";

                            using (var command = new SqlCommand(
                                passwordQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@passwordHash", passwordHash);
                                command.Parameters.AddWithValue("@studentId", studentId);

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
        public static void DeactivateStudent(int studentId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string studentQuery = @"
                    UPDATE dbo.Student
                    SET is_active = 0
                    WHERE student_id = @studentId";

                        using (var command = new SqlCommand(
                            studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Студента не знайдено.");
                        }

                        string accountQuery = @"
                    UPDATE dbo.UserAccount
                    SET is_active = 0
                    WHERE student_id = @studentId
                      AND user_role = 'Student'";

                        using (var command = new SqlCommand(
                            accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);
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
        public static void RestoreStudent(int studentId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string studentQuery = @"
                    UPDATE dbo.Student
                    SET is_active = 1
                    WHERE student_id = @studentId";

                        using (var command = new SqlCommand(
                            studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Студента не знайдено.");
                        }

                        string accountQuery = @"
                    UPDATE dbo.UserAccount
                    SET is_active = 1
                    WHERE student_id = @studentId
                      AND user_role = 'Student'";

                        using (var command = new SqlCommand(
                            accountQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException(
                                    "Обліковий запис студента не знайдено.");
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
