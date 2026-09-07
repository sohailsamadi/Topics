using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Topics.Model;
using Topics.View;

namespace Topics.Controller  
{
    public class StorageManager // This is a class that shows I have created a class that called storagemanager.
    {
        private SqlConnection conn;// It creates a private field called conn of type SqlConnection, which will be used to establish a connection to the database.
        public StorageManager(string connectionString)// This is a constructor for the StorageManager class that takes a connection string as a parameter.
        {
            try//This is a try block that attempts to create a new SqlConnection object using the provided connection string and open the connection.
            {
                conn = new SqlConnection(connectionString);// It creates a new SqlConnection object using the provided connection string.
                conn.Open();// It opens the connection to the database.
                Console.WriteLine(" connection successful.");
            }
            catch (InvalidOperationException ex)// This is a catch block that handles an InvalidOperationException,
                                                // which may occur if the connection string is invalid or if the connection is already open.
            {
                Console.WriteLine("Invalid connection string or connection already open: ");
            }
            catch (SqlException e)// This is a catch block that handles a SqlException, which may occur if there is an error while connecting to the database.
            {
                Console.WriteLine("SQL error: " + e.Message);

                Console.WriteLine("Error code: " + e.Number);

                if (e.Message.Contains("attach as auto-named database.")) ;    // This is an if statement that checks if the error message
                                                                         // contains the phrase "attach as auto-named database.",
                                                                         // which indicates that the database is already attached or the file is in use.
                {
                    Console.WriteLine("fix: Database is already attached or file is in use");

                    Console.WriteLine("`Try this");
                    Console.WriteLine("1 Remove AttachDbFilename from connection string");
                    Console.WriteLine("2 Use Initial Catalog instead ");
                    Console.WriteLine("3 Or delete/rename dublicate DB i SQL server");
                }
            }
            catch (Exception ex)// This is a catch block that handles any other exceptions that may occur while connecting to the database.
            {
                Console.WriteLine($"Error connecting to database: {ex.Message}");

            }
        }

        public List<TopicsForSubjects> AllTopicsForSubjects { get; internal set; }
        public List<TopicsForSubjects> AllTopics { get; internal set; }

        public void CloseConnection()// This is a method that closes the connection to the database if it is open.
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
                Console.WriteLine("Connection closed.");
            }
        }
        //public List<Students> GetAllStudents()// This is a method that retrieves all students from the database and returns a list of Students objects.
        //{
        //    List<Students> studentsList = new List<Students>();
        //    string query = "SELECT * FROM Students";
        //    try
        //    {
        //       using (SqlCommand command = new SqlCommand(query, conn))
        //       {
        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    Students student = new Students();
        //                    {
        //                      student.studentId = reader.GetInt32(0);
        //                      student.studentFirstname = reader.GetString(1);
        //                      student.studentLastName = reader.GetString(2);
        //                      student.studentAge = reader.GetInt32(3);
        //                      student.studentBirthDate = reader.GetDateTime(4);
        //                      student.studentGender = reader.GetString(5);
        //                      student.studentYearLevel = reader.GetInt32(6);
        //                      student.studentContactNumber = reader.GetInt64(7);
        //                      student.studentEmailAddress = reader.GetString(8);
        //                      student.studentNationalID = reader.GetInt32(9);
        //                    }
        //                    ;
        //                    studentsList.Add(student); 
        //                }
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        Console.WriteLine($"SQL Error: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error retrieving students: {ex.Message}");
        //    }
        //    return studentsList;    


        //}

        //internal int DeleteTopic(int topicId)
        //{
        //    throw new NotImplementedException();
        //}

        //internal int DeleteTopicByName(string topicName)
        //{
        //    throw new NotImplementedException();
        //}

        //internal List<TopicsForSubjects> AllTopics => throw new NotImplementedException();

        //internal int InsertTopic(string topicName)
        //{
        //    throw new NotImplementedException();
        //}

        //internal int UpdateTopic(int topicId, string topicName)
        //{
        //    throw new NotImplementedException();
        //}
    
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

        internal int DeleteTopicByName(string topicName)
        {
            throw new NotImplementedException();
        }

        internal int InsertTopic(string topicName)
        {
            throw new NotImplementedException();
        }

        internal int UpdateTopic(int topicId, string topicName)
        {
            throw new NotImplementedException();
        }
        //public List<Teachers> GetAllTeachers()// this method retrieves all teachers from the database and returns a list of Teachers objects
        //{
        //    List<Teachers> teachersList = new List<Teachers>();
        //    string query = "SELECT * FROM Teachers";
        //    try
        //    {
        //        using (SqlCommand command = new SqlCommand(query, conn))
        //        {
        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    Teachers teacher = new Teachers()
        //                    {
        //                        TeacherId = reader.GetInt32(0),
        //                        TeacherFirstName = reader.GetString(1), 
        //                        TeacherLastName = reader.GetString(2),
        //                        TeacherBirthdate = reader.GetDateTime(3),
        //                        TeacherField = reader.GetString(4),
        //                        TeacherContactNumber = reader.GetInt32(5),
        //                        TeacherEmailAddress = reader.GetString(6)
        //                    };
        //                    teachersList.Add(teacher);
        //                }
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        Console.WriteLine($"SQL Error: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error retrieving teachers: {ex.Message}");
        //    }
        //    return teachersList;
        //}
        //public List<Subjects> GetAllSubjects()
        //{
        //    List<Subjects> subjectsList = new List<Subjects>();
        //    string query = "SELECT * FROM Subjects";
        //    try
        //    {
        //        using (SqlCommand command = new SqlCommand(query, conn))
        //        {
        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    Subjects subject = new Subjects()
        //                    {
        //                        SubjectId = reader.GetInt32(0),
        //                        SubjectName = reader.GetString(1),
        //                        SubjectDescription = reader.GetString(2),
        //                        SubjectYearLevel = reader.GetInt32(3),
        //                        SubjectSemester = reader.GetInt32(4)
        //                    };
        //                    subjectsList.Add(subject);
        //                }
        //                reader.Close();
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        Console.WriteLine($"SQL Error: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error retrieving subjects: {ex.Message}");
        //    }
        //    return subjectsList;
        //}

    }
}