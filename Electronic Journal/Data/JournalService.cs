using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Electronic_Journal.Models;

namespace Electronic_Journal.Data
{
    public static class JournalService
    {

        public static List<JournalLesson> GetLessons(
            int disciplineId,
            int groupId)
        {
            var lessons = new List<JournalLesson>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                jl.lesson_id,
                jl.discipline_id,
                jl.group_id,
                jl.lesson_type_id,
                jl.lesson_number,
                jl.lesson_topic,
                lt.type_name
            FROM dbo.JournalLesson jl
            INNER JOIN dbo.LessonType lt
                ON jl.lesson_type_id = lt.lesson_type_id
            WHERE jl.discipline_id = @DisciplineId
              AND jl.group_id = @GroupId
            ORDER BY
                jl.lesson_type_id,
                jl.lesson_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@GroupId", groupId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lessons.Add(new JournalLesson
                            {
                                LessonId = reader.GetInt32(0),
                                DisciplineId = reader.GetInt32(1),
                                GroupId = reader.GetInt32(2),
                                LessonTypeId = reader.GetInt32(3),
                                LessonNumber = reader.GetInt32(4),
                                LessonTopic = reader.IsDBNull(5)
                                    ? "Тема не вказана"
                                    : reader.GetString(5),
                                LessonType = reader.GetString(6)
                            });
                        }
                    }
                }
            }

            return lessons;
        }


        public static List<JournalGrade> GetGrades(
            int disciplineId,
            int groupId,
            int teacherId)
        {
            var grades = new List<JournalGrade>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                jg.student_id,
                jg.lesson_id,
                jg.grade_value,
                jg.description
            FROM dbo.JournalGrade jg
            INNER JOIN dbo.JournalLesson jl
                ON jg.lesson_id = jl.lesson_id
            INNER JOIN dbo.Student s
                ON jg.student_id = s.student_id
            WHERE jl.discipline_id = @DisciplineId
              AND jl.group_id = @GroupId
              AND s.is_active = 1
            ORDER BY jl.lesson_type_id, jl.lesson_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@GroupId", groupId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grades.Add(new JournalGrade
                            {
                                StudentId = reader.GetInt32(0),
                                LessonId = reader.GetInt32(1),
                                GradeValue = Convert.ToDecimal(reader.GetValue(2)),
                                Description = reader.IsDBNull(3)
                                    ? string.Empty
                                    : reader.GetString(3)
                            });
                        }
                    }
                }
            }

            return grades;
        }


        public static void SaveGrade(
            int studentId,
            int lessonId,
            decimal gradeValue)
        {
            if (gradeValue < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(gradeValue),
                    "Оцінка не може бути від'ємною."
                );
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            IF EXISTS (
                SELECT 1
                FROM dbo.JournalGrade
                WHERE student_id = @StudentId
                  AND lesson_id = @LessonId
            )
            BEGIN
                UPDATE dbo.JournalGrade
                SET grade_value = @GradeValue
                WHERE student_id = @StudentId
                  AND lesson_id = @LessonId;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.JournalGrade
                    (student_id, lesson_id, grade_value, description)
                VALUES
                    (@StudentId, @LessonId, @GradeValue, N'Оцінка за заняття');
            END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@LessonId", lessonId);
                    command.Parameters.AddWithValue("@GradeValue", gradeValue);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        public static void DeleteGrade(
            int studentId,
            int lessonId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            DELETE FROM dbo.JournalGrade
            WHERE student_id = @StudentId
              AND lesson_id = @LessonId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@LessonId", lessonId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }



        public static List<JournalAttendance> GetAttendance(
            int disciplineId,
            int groupId)
        {
            var attendanceList = new List<JournalAttendance>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                ja.student_id,
                ja.lesson_id,
                ja.attendance_status
            FROM dbo.JournalAttendance ja
            INNER JOIN dbo.JournalLesson jl
                ON ja.lesson_id = jl.lesson_id
            INNER JOIN dbo.Student s
                ON ja.student_id = s.student_id
            WHERE jl.discipline_id = @DisciplineId
              AND jl.group_id = @GroupId
              AND s.is_active = 1;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@GroupId", groupId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            attendanceList.Add(new JournalAttendance
                            {
                                StudentId = reader.GetInt32(0),
                                LessonId = reader.GetInt32(1),
                                AttendanceStatus = reader.GetString(2)
                            });
                        }
                    }
                }
            }

            return attendanceList;
        }



        public static void SaveAttendance(
            int studentId,
            int lessonId,
            string status)
        {
            if (status != "Присутній" && status != "Відсутній")
                throw new ArgumentException("Некоректний статус відвідуваності.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            IF EXISTS (
                SELECT 1
                FROM dbo.JournalAttendance
                WHERE student_id = @StudentId
                  AND lesson_id = @LessonId
            )
            BEGIN
                UPDATE dbo.JournalAttendance
                SET attendance_status = @Status
                WHERE student_id = @StudentId
                  AND lesson_id = @LessonId;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.JournalAttendance
                    (student_id, lesson_id, attendance_status)
                VALUES
                    (@StudentId, @LessonId, @Status);
            END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@LessonId", lessonId);
                    command.Parameters.AddWithValue("@Status", status);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }


        public static void DeleteAttendance(
            int studentId,
            int lessonId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            DELETE FROM dbo.JournalAttendance
            WHERE student_id = @StudentId
              AND lesson_id = @LessonId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@LessonId", lessonId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public static void CreateLesson(
    int disciplineId,
    int groupId,
    int lessonTypeId,
    int lessonNumber,
    string description)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            INSERT INTO dbo.JournalLesson
                (discipline_id, group_id, lesson_type_id,
                 lesson_number, lesson_topic)
            VALUES
                (@DisciplineId, @GroupId, @LessonTypeId,
                 @LessonNumber, @Description);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@GroupId", groupId);
                    command.Parameters.AddWithValue("@LessonTypeId", lessonTypeId);
                    command.Parameters.AddWithValue("@LessonNumber", lessonNumber);
                    command.Parameters.AddWithValue("@Description",
                        string.IsNullOrWhiteSpace(description)
                            ? DBNull.Value
                            : description);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
        public static void UpdateLesson(
    int lessonId,
    int lessonTypeId,
    int lessonNumber,
    string description)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            UPDATE dbo.JournalLesson
            SET lesson_type_id = @LessonTypeId,
                lesson_number = @LessonNumber,
                lesson_topic = @Description
            WHERE lesson_id = @LessonId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@LessonId", lessonId);
                    command.Parameters.AddWithValue("@LessonTypeId", lessonTypeId);
                    command.Parameters.AddWithValue("@LessonNumber", lessonNumber);
                    command.Parameters.AddWithValue(
                        "@Description",
                        string.IsNullOrWhiteSpace(description)
                            ? DBNull.Value
                            : description);

                    connection.Open();
                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        throw new Exception("Заняття не знайдено.");
                }
            }
        }
        public static void DeleteLesson(int lessonId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Видаляємо оцінки
                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM dbo.JournalGrade WHERE lesson_id = @LessonId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@LessonId", lessonId);
                            command.ExecuteNonQuery();
                        }

                        // Видаляємо відвідуваність
                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM dbo.JournalAttendance WHERE lesson_id = @LessonId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@LessonId", lessonId);
                            command.ExecuteNonQuery();
                        }

                        // Видаляємо саме заняття
                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM dbo.JournalLesson WHERE lesson_id = @LessonId",
                            connection, transaction))
                        {
                            command.Parameters.AddWithValue("@LessonId", lessonId);

                            if (command.ExecuteNonQuery() == 0)
                                throw new Exception("Заняття не знайдено.");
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
        public static DataTable GetStudentGradeTotals(int studentId)
        {
            DataTable result = new DataTable();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                d.discipline_name AS Subject,
                COALESCE(SUM(jg.grade_value), 0) AS Total
            FROM dbo.Student s
            INNER JOIN dbo.Discipline d
                ON d.group_id = s.group_id
                AND d.is_active = 1
            LEFT JOIN dbo.JournalLesson jl
                ON jl.discipline_id = d.discipline_id
                AND jl.group_id = s.group_id
            LEFT JOIN dbo.JournalGrade jg
                ON jg.lesson_id = jl.lesson_id
                AND jg.student_id = s.student_id
            WHERE s.student_id = @StudentId
                AND s.is_active = 1
            GROUP BY d.discipline_id, d.discipline_name
            ORDER BY d.discipline_name;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        result.Load(reader);
                    }
                }
            }

            return result;
        }
    }
}