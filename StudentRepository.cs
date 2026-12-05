
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public class StudentRepository
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";

        // Test database connection
        public bool TestConnection()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();
                return true;
            }
        }

        // READ: Retrieve all students
        public DataTable GetAll()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"SELECT StudentId, FullName,
                                 Course, YearLevel
                                 FROM dbo.Students
                                 ORDER BY StudentId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        table.Load(reader);
                    }
                }
            }

            return table;
        }

        // CREATE: Add a student
        public bool Add(string fullName, string course, int yearLevel)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO dbo.Students
                                 (FullName, Course, YearLevel)
                                 VALUES
                                 (@FullName, @Course, @YearLevel)";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 100).Value = fullName;

                    command.Parameters.Add(
                        "@Course", SqlDbType.NVarChar, 20).Value = course;

                    command.Parameters.Add(
                        "@YearLevel", SqlDbType.Int).Value = yearLevel;

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // UPDATE: Edit the selected student
        public bool Update(int studentId, string fullName,
                           string course, int yearLevel)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"UPDATE dbo.Students
                                 SET FullName = @FullName,
                                     Course = @Course,
                                     YearLevel = @YearLevel
                                 WHERE StudentId = @StudentId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@StudentId", SqlDbType.Int).Value = studentId;

                    command.Parameters.Add(
                        "@FullName", SqlDbType.NVarChar, 100).Value = fullName;

                    command.Parameters.Add(
                        "@Course", SqlDbType.NVarChar, 20).Value = course;

                    command.Parameters.Add(
                        "@YearLevel", SqlDbType.Int).Value = yearLevel;

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }

        // DELETE: Remove the selected student
        public bool Delete(int studentId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"DELETE FROM dbo.Students
                                 WHERE StudentId = @StudentId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@StudentId", SqlDbType.Int).Value = studentId;

                    connection.Open();

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }
    }
}
