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
                s.group_id
            FROM dbo.Student s
            INNER JOIN dbo.[Group] g
                ON s.group_id = g.group_id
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
                            GroupId = reader.GetInt32(3)
                        };

                        students.Add(student);
                    }
                }
            }

            return students;
        }
    }
}
