using Electronic_Journal.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace Electronic_Journal.Data
{
    internal class DisciplineService
    {
        public static List<Discipline> GetAllDisciplines()
        {
            List<Discipline> disciplines = new List<Discipline>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        d.discipline_id,
                        d.discipline_name,
                        t.teacher_id,
                        t.first_name + N' ' + t.last_name AS teacher_name,
                        g.group_id,
                        g.group_number,
                        d.is_active
                    FROM Discipline d
                    INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
                    INNER JOIN [Group] g ON d.group_id = g.group_id
                    WHERE t.is_active = 1 AND g.is_active = 1
                    ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        disciplines.Add(new Discipline
                        {
                            DisciplineId = reader.GetInt32(0),
                            DisciplineName = reader.GetString(1),
                            TeacherId = reader.GetInt32(2),
                            TeacherName = reader.GetString(3),
                            GroupId = reader.GetInt32(4),
                            GroupNumber = reader.GetString(5),
                            IsActive = reader.GetBoolean(6)
                        });
                    }
                }
            }

            return disciplines;
        }
        public static List<Discipline> GetActiveDisciplines()
        {
            List<Discipline> disciplines = new List<Discipline>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                d.discipline_id,
                d.discipline_name,
                t.teacher_id,
                t.first_name + N' ' + t.last_name AS teacher_name,
                g.group_id,
                g.group_number,
                d.is_active
            FROM Discipline d
            INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
            INNER JOIN [Group] g ON d.group_id = g.group_id
            WHERE d.is_active = 1
                AND t.is_active = 1
                AND g.is_active = 1
            ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        disciplines.Add(new Discipline
                        {
                            DisciplineId = reader.GetInt32(0),
                            DisciplineName = reader.GetString(1),
                            TeacherId = reader.GetInt32(2),
                            TeacherName = reader.GetString(3),
                            GroupId = reader.GetInt32(4),
                            GroupNumber = reader.GetString(5),
                            IsActive = reader.GetBoolean(6)
                        });
                    }
                }
            }

            return disciplines;
        }

        public static List<Discipline> GetDisciplinesByTeacher(int teacherId)
        {
            List<Discipline> disciplines = new List<Discipline>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                d.discipline_id,
                d.discipline_name,
                t.teacher_id,
                t.first_name + N' ' + t.last_name AS teacher_name,
                g.group_id,
                g.group_number,
                d.is_active
            FROM Discipline d
            INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
            INNER JOIN [Group] g ON d.group_id = g.group_id
            WHERE d.teacher_id = @TeacherId
                AND d.is_active = 1
                AND t.is_active = 1
                AND g.is_active = 1
            ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            disciplines.Add(new Discipline
                            {
                                DisciplineId = reader.GetInt32(0),
                                DisciplineName = reader.GetString(1),
                                TeacherId = reader.GetInt32(2),
                                TeacherName = reader.GetString(3),
                                GroupId = reader.GetInt32(4),
                                GroupNumber = reader.GetString(5),
                                IsActive = reader.GetBoolean(6)
                            });
                        }
                    }
                }
            }

            return disciplines;
        }

        public static List<Discipline> GetArchivedDisciplinesByTeacher(int teacherId)
        {
            List<Discipline> disciplines = new List<Discipline>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                d.discipline_id,
                d.discipline_name,
                t.teacher_id,
                t.first_name + N' ' + t.last_name AS teacher_name,
                g.group_id,
                g.group_number,
                d.is_active
            FROM Discipline d
            INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
            INNER JOIN [Group] g ON d.group_id = g.group_id
            WHERE d.teacher_id = @TeacherId
                AND d.is_active = 0
            ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            disciplines.Add(new Discipline
                            {
                                DisciplineId = reader.GetInt32(0),
                                DisciplineName = reader.GetString(1),
                                TeacherId = reader.GetInt32(2),
                                TeacherName = reader.GetString(3),
                                GroupId = reader.GetInt32(4),
                                GroupNumber = reader.GetString(5),
                                IsActive = reader.GetBoolean(6)
                            });
                        }
                    }
                }
            }

            return disciplines;
        }

        public static Discipline? GetDisciplineById(int disciplineId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                d.discipline_id,
                d.discipline_name,
                t.teacher_id,
                t.first_name + N' ' + t.last_name AS teacher_name,
                g.group_id,
                g.group_number,
                d.is_active
            FROM Discipline d
            INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
            INNER JOIN [Group] g ON d.group_id = g.group_id
            WHERE d.discipline_id = @DisciplineId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Discipline
                            {
                                DisciplineId = reader.GetInt32(0),
                                DisciplineName = reader.GetString(1),
                                TeacherId = reader.GetInt32(2),
                                TeacherName = reader.GetString(3),
                                GroupId = reader.GetInt32(4),
                                GroupNumber = reader.GetString(5),
                                IsActive = reader.GetBoolean(6)
                            };
                        }
                    }
                }
            }

            return null;
        }
        public static List<Discipline> GetArchivedDisciplines()
        {
            List<Discipline> disciplines = new List<Discipline>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                d.discipline_id,
                d.discipline_name,
                t.teacher_id,
                t.first_name + N' ' + t.last_name AS teacher_name,
                g.group_id,
                g.group_number,
                d.is_active
            FROM Discipline d
            INNER JOIN Teacher t ON d.teacher_id = t.teacher_id
            INNER JOIN [Group] g ON d.group_id = g.group_id
            WHERE d.is_active = 0
            ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        disciplines.Add(new Discipline
                        {
                            DisciplineId = reader.GetInt32(0),
                            DisciplineName = reader.GetString(1),
                            TeacherId = reader.GetInt32(2),
                            TeacherName = reader.GetString(3),
                            GroupId = reader.GetInt32(4),
                            GroupNumber = reader.GetString(5),
                            IsActive = reader.GetBoolean(6)
                        });
                    }
                }
            }

            return disciplines;
        }
        public static void DeactivateDiscipline(int disciplineId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE Discipline
            SET is_active = 0
            WHERE discipline_id = @DisciplineId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Предмет не знайдено.");
                    }
                }
            }
        }
        public static void RestoreDiscipline(int disciplineId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE Discipline
            SET is_active = 1
            WHERE discipline_id = @DisciplineId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Предмет не знайдено.");
                    }
                }
            }
        }
        public static void CreateDiscipline(string disciplineName, int teacherId, int groupId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            INSERT INTO Discipline
                (discipline_name, teacher_id, group_id, is_active)
            VALUES
                (@DisciplineName, @TeacherId, @GroupId, 1);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineName", disciplineName);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);
                    command.Parameters.AddWithValue("@GroupId", groupId);

                    command.ExecuteNonQuery();
                }
            }
        }
        public static void UpdateDiscipline(
    int disciplineId,
    string disciplineName,
    int teacherId,
    int groupId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE Discipline
            SET
                discipline_name = @DisciplineName,
                teacher_id = @TeacherId,
                group_id = @GroupId
            WHERE discipline_id = @DisciplineId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@DisciplineName", disciplineName);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);
                    command.Parameters.AddWithValue("@GroupId", groupId);

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Предмет не знайдено.");
                    }
                }
            }
        }
    }
}
