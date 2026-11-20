using Electronic_Journal.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using Electronic_Journal.Data;

namespace Electronic_Journal.Data
{
    internal class GroupService
    {
        public static List<Group> GetAllGroups()
        {
            List<Group> groups = new List<Group>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        g.group_id,
                        g.group_number,
                        g.group_name,
                        g.is_active,
                        COUNT(s.student_id) AS student_count
                    FROM dbo.[Group] g
                    LEFT JOIN dbo.Student s
                        ON g.group_id = s.group_id
                        AND s.is_active = 1
                    WHERE g.is_active = 1
                    GROUP BY
                        g.group_id,
                        g.group_number,
                        g.group_name,
                        g.is_active
                    ORDER BY g.group_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new Group
                        {
                            GroupId = reader.GetInt32(0),
                            GroupNumber = reader.GetString(1),
                            GroupName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3),
                            StudentCount = reader.GetInt32(4)
                        });
                    }
                }
            }

            return groups;
        }
        public static List<Group> GetArchivedGroups()
        {
            List<Group> groups = new List<Group>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                g.group_id,
                g.group_number,
                g.group_name,
                g.is_active,
                COUNT(s.student_id) AS student_count
            FROM dbo.[Group] g
            LEFT JOIN dbo.Student s
                ON g.group_id = s.group_id
                AND s.is_active = 1
            WHERE g.is_active = 0
            GROUP BY
                g.group_id,
                g.group_number,
                g.group_name,
                g.is_active
            ORDER BY g.group_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new Group
                        {
                            GroupId = reader.GetInt32(0),
                            GroupNumber = reader.GetString(1),
                            GroupName = reader.GetString(2),
                            IsActive = reader.GetBoolean(3),
                            StudentCount = reader.GetInt32(4)
                        });
                    }
                }
            }

            return groups;
        }
        public static void CreateGroup(string groupNumber, string groupName)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string checkQuery = @"
            SELECT COUNT(*)
            FROM dbo.[Group]
            WHERE group_number = @group_number;";

                using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@group_number", groupNumber);

                    int count = (int)checkCommand.ExecuteScalar();

                    if (count > 0)
                    {
                        throw new Exception("Група з таким номером уже існує.");
                    }
                }

                string query = @"
            INSERT INTO dbo.[Group] (group_number, group_name, is_active)
            VALUES (@group_number, @group_name, 1);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@group_number", groupNumber);
                    command.Parameters.AddWithValue("@group_name", groupName);

                    command.ExecuteNonQuery();
                }
            }
        }
        public static void UpdateGroup(int groupId, string groupNumber, string groupName)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string checkQuery = @"
            SELECT COUNT(*)
            FROM dbo.[Group]
            WHERE group_number = @group_number
              AND group_id <> @group_id;";

                using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@group_number", groupNumber);
                    checkCommand.Parameters.AddWithValue("@group_id", groupId);

                    int count = (int)checkCommand.ExecuteScalar();

                    if (count > 0)
                    {
                        throw new Exception("Інша група з таким номером уже існує.");
                    }
                }

                string query = @"
            UPDATE dbo.[Group]
            SET group_number = @group_number,
                group_name = @group_name
            WHERE group_id = @group_id;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@group_number", groupNumber);
                    command.Parameters.AddWithValue("@group_name", groupName);
                    command.Parameters.AddWithValue("@group_id", groupId);

                    command.ExecuteNonQuery();
                }
            }
        }
        public static void DeactivateGroup(int groupId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.[Group]
            SET is_active = 0
            WHERE group_id = @group_id;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@group_id", groupId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Групу не знайдено.");
                    }
                }
            }
        }
        public static void RestoreGroup(int groupId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.[Group]
            SET is_active = 1
            WHERE group_id = @group_id;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@group_id", groupId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Групу не знайдено.");
                    }
                }
            }
        }
        public static List<Student> GetStudentsByGroupId(int groupId, bool showArchived = false)
        {
            List<Student> students = new List<Student>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                student_id,
                first_name,
                last_name,
                group_id
            FROM dbo.Student
            WHERE group_id = @group_id
              AND is_active = @is_active
            ORDER BY last_name, first_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@group_id", groupId);
                    command.Parameters.AddWithValue("@is_active", !showArchived);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                StudentId = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                GroupId = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            return students;
        }
    }
}