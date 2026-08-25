using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Topics.Model;

namespace Topics.Controller
{
    public class StorageManager 
    {
        private SqlConnection conn;
        public StorageManager(string connectionString)
        {
            try
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
                Console.WriteLine(" connection successful.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Invalid connection string or connection already open: ");
            }
            catch (SqlException e)
            {
                Console.WriteLine("SQL error: " + e.Message);

                Console.WriteLine("Error code: " + e.Number);

                if (e.Message.Contains("attach as auto-named database."))
                {
                    Console.WriteLine("fix: Database is already attached or file is in use");

                    Console.WriteLine("`Try this");
                    Console.WriteLine("1 Remove AttachDbFilename from connection string");
                    Console.WriteLine("2 Use Initial Catalog instead ");
                    Console.WriteLine("3 Or delete/rename dublicate DB i SQL server");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");

            }
        }
        public void CloseConnection()
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
                Console.WriteLine("Connection closed.");
            }
        }
        public List<Students> GetAllStudents()
        {
            List<Students> studentsList = new List<Students>();
            string query = "SELECT * FROM Students";
            try
            {
               using (SqlCommand command = new SqlCommand(query, conn))
               {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Students student = new Students();
                            {
                                student.studentId = reader.GetInt32(0);
                                student.studentFirstname = reader.GetString(1);
                                student.studentLastName = reader.GetString(2);
                                student.studentEmailAddress = reader.GetString(3);
                                student.studentYearLevel = reader.GetInt32(4);
                                student.studentBirthDate = reader.GetDateTime(5);
                                student.studentGender = reader.GetString(6);
                                student.studentContactNumber = reader.GetInt32(7);
                                student.studentACNumber = reader.GetInt32(8);
                            };
                            studentsList.Add(student);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving students: {ex.Message}");
            }
            return studentsList;    


        }
        public List<TopicForSubjects> GetAllTopics()
        {
            List<TopicForSubjects> topicsList = new List<TopicForSubjects>();
            string query = "SELECT * FROM Topics";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TopicForSubjects topic = new TopicForSubjects()
                            {
                                topicName = reader.GetString(1),
                                topicLevel = reader.GetInt32(2),
                                topicDescription = reader.GetString(3),
                                topicSubject = reader.GetString(4),
                                topicPages = reader.GetInt32(5)
                            };
                            topicsList.Add(topic);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving topics: {ex.Message}");
            }
            return topicsList;
        }
        public List<Teachers> GetAllTeachers()// this method retrieves all teachers from the database and returns a list of Teachers objects
        {
            List<Teachers> teachersList = new List<Teachers>();
            string query = "SELECT * FROM Teachers";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Teachers teacher = new Teachers()
                            {
                                TeacherId = reader.GetInt32(0),
                                TeacherFirstName = reader.GetString(1), 
                                TeacherLastName = reader.GetString(2),
                                TeacherBirthdate = reader.GetDateTime(3),
                                TeacherField = reader.GetString(4),
                                TeacherContactNumber = reader.GetInt32(5),
                                TeacherEmailAddress = reader.GetString(6)
                            };
                            teachersList.Add(teacher);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving teachers: {ex.Message}");
            }
            return teachersList;
        }
        public List<Subjects> GetAllSubjects()
        {
            List<Subjects> subjectsList = new List<Subjects>();
            string query = "SELECT * FROM Subjects";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Subjects subject = new Subjects()
                            {
                                SubjectId = reader.GetInt32(0),
                                SubjectName = reader.GetString(1),
                                SubjectDescription = reader.GetString(2),
                                SubjectYearLevel = reader.GetInt32(3),
                                SubjectSemester = reader.GetInt32(4)
                            };
                            subjectsList.Add(subject);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving subjects: {ex.Message}");
            }
            return subjectsList;
        }
       /** public List<StudentSubject> GetAllStudentSubjects()
        {
            List<StudentSubject> studentSubjectsList = new List<StudentSubject>();
            string query = "SELECT * FROM StudentSubjects";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentSubject studentSubject = new StudentSubject
                            {
                                StudentId = reader.GetInt32(0),
                                SubjectId = reader.GetInt32(1)
                                StudentSubjectID= reader.GetInt32(2)
                                SubjectName = reader.GetString(3)

                            };
                            studentSubjectsList.Add(studentSubject);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving student subjects: {ex.Message}");
            }
            return studentSubjectsList; 
        } **/
        public List<TeacherSubject> GetAllTeacherSubjects()
        {
            List<TeacherSubject> teacherSubjectsList = new List<TeacherSubject>();
            string query = "SELECT * FROM TeacherSubjects";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TeacherSubject teacherSubject = new TeacherSubject
                            {
                                TeacherId = reader.GetInt32(0),
                                SubjectId = reader.GetInt32(1)
                                TeacherSubjectID = reader.GetInt32(2)
                            };
                            teacherSubjectsList.Add(teacherSubject);
                        }
                        reader.Close();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving teacher subjects: {ex.Message}");
            }
            return teacherSubjectsList;
        }
    }
}
