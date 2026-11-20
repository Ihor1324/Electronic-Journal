using System;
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
                s.schedule_id,
                s.lesson_date,
                s.lesson_topic,
                lt.type_name
            FROM dbo.Schedule s
            INNER JOIN dbo.LessonType lt
                ON s.lesson_type_id = lt.lesson_type_id
            WHERE s.discipline_id = @DisciplineId
                AND s.group_id = @GroupId
            ORDER BY s.lesson_date;";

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
                                ScheduleId = reader.GetInt32(0),
                                LessonDate = reader.GetDateTime(1),
                                LessonTopic = reader.IsDBNull(2)
                                    ? "Тема не вказана"
                                    : reader.GetString(2),
                                LessonType = reader.GetString(3)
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
                gr.student_id,
                gr.discipline_id,
                gr.grade_date,
                gr.grade_value
            FROM dbo.Grade gr
            INNER JOIN dbo.Student s
                ON gr.student_id = s.student_id
            WHERE gr.discipline_id = @DisciplineId
                AND s.group_id = @GroupId
                AND gr.teacher_id = @TeacherId
                AND s.is_active = 1
            ORDER BY gr.grade_date;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@GroupId", groupId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            grades.Add(new JournalGrade
                            {
                                StudentId = reader.GetInt32(0),
                                DisciplineId = reader.GetInt32(1),
                                GradeDate = reader.GetDateTime(2),
                                GradeValue = Convert.ToDecimal(reader.GetValue(3))
                            });
                        }
                    }
                }
            }

            return grades;
        }
        public static void SaveGrade(
    int studentId,
    int disciplineId,
    int teacherId,
    decimal gradeValue,
    DateTime gradeDate)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            IF EXISTS (
                SELECT 1
                FROM dbo.Grade
                WHERE student_id = @StudentId
                  AND discipline_id = @DisciplineId
                  AND teacher_id = @TeacherId
                  AND grade_date = @GradeDate
            )
            BEGIN
                UPDATE dbo.Grade
                SET grade_value = @GradeValue
                WHERE student_id = @StudentId
                  AND discipline_id = @DisciplineId
                  AND teacher_id = @TeacherId
                  AND grade_date = @GradeDate;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.Grade
                (
                    student_id,
                    discipline_id,
                    teacher_id,
                    grade_value,
                    grade_date,
                    description
                )
                VALUES
                (
                    @StudentId,
                    @DisciplineId,
                    @TeacherId,
                    @GradeValue,
                    @GradeDate,
                    N'Оцінка за заняття'
                );
            END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@DisciplineId", disciplineId);
                    command.Parameters.AddWithValue("@TeacherId", teacherId);
                    command.Parameters.AddWithValue("@GradeValue", gradeValue);
                    command.Parameters.AddWithValue("@GradeDate", gradeDate.Date);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}