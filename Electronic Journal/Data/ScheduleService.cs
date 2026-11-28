using Electronic_Journal.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace Electronic_Journal.Data
{
    internal class ScheduleService
    {
        public static List<ScheduledLesson> GetUpcomingLessons(int teacherId)
        {
            List<ScheduledLesson> lessons = new List<ScheduledLesson>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                s.schedule_id,
                s.lesson_date,
                s.lesson_number,
                d.discipline_name,
                g.group_number,
                lt.type_name
            FROM Schedule s
            INNER JOIN Discipline d ON s.discipline_id = d.discipline_id
            INNER JOIN [Group] g ON s.group_id = g.group_id
            INNER JOIN LessonType lt ON s.lesson_type_id = lt.lesson_type_id
            WHERE s.teacher_id = @TeacherId
                AND s.lesson_date >= CAST(GETDATE() AS date)
            ORDER BY s.lesson_date, s.lesson_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int lessonNumber = reader.GetInt32(2);

                            lessons.Add(new ScheduledLesson
                            {
                                ScheduleId = reader.GetInt32(0),
                                LessonDate = reader.GetDateTime(1),
                                Time = GetLessonTime(lessonNumber),
                                DisciplineName = reader.GetString(3),
                                GroupNumber = reader.GetString(4),
                                LessonType = reader.GetString(5)
                            });
                        }
                    }
                }
            }

            return lessons;
        }

        public static List<ScheduledLesson> GetLessonsForWeek(int teacherId, DateTime weekStart)
        {
            List<ScheduledLesson> lessons = new List<ScheduledLesson>();

            DateTime weekEnd = weekStart.AddDays(5);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                s.schedule_id,
                s.lesson_date,
                s.lesson_number,
                d.discipline_name,
                g.group_number,
                lt.type_name
            FROM Schedule s
            INNER JOIN Discipline d ON s.discipline_id = d.discipline_id
            INNER JOIN [Group] g ON s.group_id = g.group_id
            INNER JOIN LessonType lt ON s.lesson_type_id = lt.lesson_type_id
            WHERE s.teacher_id = @TeacherId
                AND s.lesson_date >= @WeekStart
                AND s.lesson_date < @WeekEnd
            ORDER BY s.lesson_date, s.lesson_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TeacherId", teacherId);
                    command.Parameters.AddWithValue("@WeekStart", weekStart.Date);
                    command.Parameters.AddWithValue("@WeekEnd", weekEnd.Date);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int lessonNumber = reader.GetInt32(2);

                            lessons.Add(new ScheduledLesson
                            {
                                ScheduleId = reader.GetInt32(0),
                                LessonDate = reader.GetDateTime(1),
                                LessonNumber = lessonNumber,
                                Time = GetLessonTime(lessonNumber),
                                DisciplineName = reader.GetString(3),
                                GroupNumber = reader.GetString(4),
                                LessonType = reader.GetString(5)
                            });
                        }
                    }
                }
            }

            return lessons;
        }
        private static string GetLessonTime(int lessonNumber)
        {
            return lessonNumber switch
            {
                1 => "08:20–09:40",
                2 => "09:50–11:10",
                3 => "11:30–12:50",
                4 => "13:00–14:20",
                5 => "14:40–16:00",
                6 => "16:10–17:30",
                _ => "Невідомо"
            };
        }

        public static List<ScheduledLesson> GetLessonsForGroupForWeek(
            int groupId,
            DateTime weekStart)
        {
            List<ScheduledLesson> lessons = new List<ScheduledLesson>();

            DateTime weekEnd = weekStart.AddDays(5);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            SELECT
                s.schedule_id,
                s.lesson_date,
                s.lesson_number,
                d.discipline_name,
                g.group_number,
                lt.type_name
            FROM Schedule s
            INNER JOIN Discipline d ON s.discipline_id = d.discipline_id
            INNER JOIN [Group] g ON s.group_id = g.group_id
            INNER JOIN LessonType lt ON s.lesson_type_id = lt.lesson_type_id
            WHERE s.group_id = @GroupId
                AND s.lesson_date >= @WeekStart
                AND s.lesson_date < @WeekEnd
            ORDER BY s.lesson_date, s.lesson_number;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GroupId", groupId);
                    command.Parameters.AddWithValue("@WeekStart", weekStart.Date);
                    command.Parameters.AddWithValue("@WeekEnd", weekEnd.Date);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int lessonNumber = reader.GetInt32(2);

                            lessons.Add(new ScheduledLesson
                            {
                                ScheduleId = reader.GetInt32(0),
                                LessonDate = reader.GetDateTime(1),
                                LessonNumber = lessonNumber,
                                Time = GetLessonTime(lessonNumber),
                                DisciplineName = reader.GetString(3),
                                GroupNumber = reader.GetString(4),
                                LessonType = reader.GetString(5)
                            });
                        }
                    }
                }
            }

            return lessons;
        }

    }
}