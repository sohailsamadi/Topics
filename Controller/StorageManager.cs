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

        public void CloseConnection()// This is a method that closes the connection to the database if it is open.
        {
            if (conn != null && conn.State == System.Data.ConnectionState.Open)
            {
                conn.Close();
                Console.WriteLine("Connection closed.");
            }
        }
        public List<Students> GetAllStudents()// This is a method that retrieves all students from the database and returns a list of Students objects.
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
                                student.studentAge = reader.GetInt32(3);
                                student.studentBirthDate = reader.GetDateTime(4);
                                student.studentGender = reader.GetString(5);
                                student.studentYearLevel = reader.GetInt32(6);
                                student.studentContactNumber = reader.GetInt64(7);
                                student.studentEmailAddress = reader.GetString(8);
                            }
                            ;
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
        public int ViewAllStudents()
        {
            List<Students> studentsList = GetAllStudents();
            if (studentsList.Count == 0)
            {
                Console.WriteLine("No students found.");
                return 0;
            }
            else
            {
                Console.WriteLine("Students List:");
                foreach (Students student in studentsList)
                {
                    Console.WriteLine($"ID: {student.studentId}, First Name: {student.studentFirstname}," +
                        $" Last Name: {student.studentLastName}, Age: {student.studentAge}, Birth Date: {student.studentBirthDate.ToShortDateString()}," +
                        $" Gender: {student.studentGender}, Year Level: {student.studentYearLevel}," +
                        $" Contact Number: {student.studentContactNumber}, Email Address: {student.studentEmailAddress}");
                }
                return studentsList.Count;
            }
        }
        public int UpdateStudent(int studentId, string newFirstName, string newLastName, int newAge,
            DateTime newBirthDate, string newGender, int newYearLevel, long newContactNumber, string newEmailAddress)
        {
            string query = "UPDATE Students SET studentFirstname = @newFirstName, studentLastName" +
                " = @newLastName, studentAge = @newAge, studentBirthDate = @newBirthDate, studentGender" +
                " = @newGender, studentYearLevel = @newYearLevel, studentContactNumber = @newContactNumber, studentEmailAddress = @newEmailAddress WHERE studentId = @studentId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@newFirstName", newFirstName);
                    command.Parameters.AddWithValue("@newLastName", newLastName);
                    command.Parameters.AddWithValue("@newAge", newAge);
                    command.Parameters.AddWithValue("@newBirthDate", newBirthDate);
                    command.Parameters.AddWithValue("@newGender", newGender);
                    command.Parameters.AddWithValue("@newYearLevel", newYearLevel);
                    command.Parameters.AddWithValue("@newContactNumber", newContactNumber);
                    command.Parameters.AddWithValue("@newEmailAddress", newEmailAddress);
                    command.Parameters.AddWithValue("@studentId", studentId);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating student: {ex.Message}");
                return 0;
            }
        }
        public int InsertStudent(string firstName, string lastName, int age, DateTime birthDate,
        
            string gender, int yearLevel, long contactNumber, string emailAddress)
        {
            string query = "INSERT INTO Students (studentFirstname, studentLastName, studentAge, studentBirthDate, studentGender, studentYearLevel, studentContactNumber, studentEmailAddress) " +
                           "VALUES (@firstName, @lastName, @age, @birthDate, @gender, @yearLevel, @contactNumber, @emailAddress); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new student into the Students table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@age", age);
                    command.Parameters.AddWithValue("@birthDate", birthDate);
                    command.Parameters.AddWithValue("@gender", gender);
                    command.Parameters.AddWithValue("@yearLevel", yearLevel);
                    command.Parameters.AddWithValue("@contactNumber", contactNumber);
                    command.Parameters.AddWithValue("@emailAddress", emailAddress);

                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
        }
        public int DeleteStudent(int studentId, string studentFirtsName, string lastName, int age, DateTime
            birthDate, string gender, int yearLevel, long contactNumber, string emailAddress)
        {
            string query = "DELETE FROM Students WHERE studentId = @studentId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@studentId", studentId);
                    command.Parameters.AddWithValue("@studentFirtsName", studentFirtsName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@age", age);
                    command.Parameters.AddWithValue("@birthDate", birthDate);
                    command.Parameters.AddWithValue("@gender", gender);
                    command.Parameters.AddWithValue("@yearLevel", yearLevel);
                    command.Parameters.AddWithValue("@contactNumber", contactNumber);
                    command.Parameters.AddWithValue("@emailAddress", emailAddress);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting student: {ex.Message}");
                return 0;
            }
        }
        public List<Model.TopicForSubjects> GetAllTopics()// this method retrieves all topics from the database and returns a list of TopicForSubjects objects
        {
            List<Model.TopicForSubjects> topicsList = new List<Model.TopicForSubjects>();
            string query = "SELECT * FROM Topics";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Model.TopicForSubjects topic = new Model.TopicForSubjects()
                            {
                                topicName = reader.GetString(0),
                                topicDescription = reader.GetString(1),
                                topicLevel = reader.GetInt32(2),
                                topicSubject = reader.GetString(3),
                                topicPages = reader.GetInt32(4)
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
        public int ViewAllTopics()
        {
            List<Model.TopicForSubjects> topicsList = GetAllTopics();
            if (topicsList.Count == 0)
            {
                Console.WriteLine("No topics found.");
                return 0;
            }
            else
            {
                Console.WriteLine("Topics List:");
                foreach (Model.TopicForSubjects topic in topicsList)
                {
                    Console.WriteLine($"Name: {topic.topicName}, Level: {topic.topicLevel}, Description: {topic.topicDescription}," +
                        $" Subject: {topic.topicSubject}, Pages: {topic.topicPages}");
                }
                return topicsList.Count;
            }
        }
        public int UpdateTopic(int topicId, string newTopicName , string newTopicDescription, int newTopicLevel, string newTopicSubject, int newTopicPages)
        {
            string query = "UPDATE Topics SET topicName = @newTopicName, topicDescription = @newTopicDescription, topicLevel = @newTopicLevel, topicSubject = @newTopicSubject, topicPages = @newTopicPages WHERE topicId = @topicId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@newTopicName", newTopicName);
                    command.Parameters.AddWithValue("@newTopicDescription", newTopicDescription);
                    command.Parameters.AddWithValue("@newTopicLevel", newTopicLevel);
                    command.Parameters.AddWithValue("@newTopicSubject", newTopicSubject);
                    command.Parameters.AddWithValue("@newTopicPages", newTopicPages);
                    command.Parameters.AddWithValue("@topicId", topicId);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating topic: {ex.Message}");
                return 0;
            }
        }
        public int InsertTopic(string topicName, string description, int topicLevel, string topicSubject, int topicPages)
        {
            string query = "INSERT INTO Topics (topicName, topicDescription, topicLevel, topicSubject, topicPages) " +
                           "VALUES (@topicName, @topicDescription, @topicLevel, @topicSubject, @topicPages); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new topic into the Topics table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@topicName", topicName);
                    command.Parameters.AddWithValue("@topicDescription", description);
                    command.Parameters.AddWithValue("@topicLevel", topicLevel);
                    command.Parameters.AddWithValue("@topicSubject", topicSubject);
                    command.Parameters.AddWithValue("@topicPages", topicPages);
                    object result = command.ExecuteScalar(); // ExecuteScalar is used to retrieve the generated ID.
                    return Convert.ToInt32(result); // Convert the result to an integer and return it.
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return -1; // Return -1 to indicate an error occurred during insertion.
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inserting topic: {ex.Message}");
                return -1; // Return -1 to indicate an error occurred during insertion.
            }
        }
        public int DeleteTopic(string TopicName, string TopicDescription, int TopicLevel, string TopicSubject, int TopicPages)
        {
            string query = "DELETE FROM Topics WHERE topicName = @TopicName AND topicDescription = @TopicDescription AND topicLevel = @TopicLevel AND topicSubject = @TopicSubject AND topicPages = @TopicPages";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@TopicName", TopicName);
                    command.Parameters.AddWithValue("@TopicDescription", TopicDescription);
                    command.Parameters.AddWithValue("@TopicLevel", TopicLevel);
                    command.Parameters.AddWithValue("@TopicSubject", TopicSubject);
                    command.Parameters.AddWithValue("@TopicPages", TopicPages);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting topic: {ex.Message}");
                return 0;
            }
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
        public int ViewAllTeachers()
        {
            List<Teachers> teachersList = GetAllTeachers();
            if (teachersList.Count == 0)
            {
                Console.WriteLine("No teachers found.");
                return 0;
            }
            else
            {
                Console.WriteLine("Teachers List:");
                foreach (Teachers teacher in teachersList)
                {
                    Console.WriteLine($"ID: {teacher.TeacherId}, First Name: {teacher.TeacherFirstName}," +
                        $" Last Name: {teacher.TeacherLastName}, Birth Date: {teacher.TeacherBirthdate.ToShortDateString()}," +
                        $" Field: {teacher.TeacherField}, Contact Number: {teacher.TeacherContactNumber}," +
                        $" Email Address: {teacher.TeacherEmailAddress}");
                }
                return teachersList.Count;
            }
        }
        public int UpdateTeacher(int teacherId, string newFirstName, string newLastName, DateTime newBirthdate,
            string newField, int newContactNumber, string newEmailAddress)
        {
            string query = "UPDATE Teachers SET TeacherFirstName = @newFirstName, TeacherLastName = @newLastName, TeacherBirthdate = @newBirthdate, TeacherField = @newField, TeacherContactNumber = @newContactNumber, TeacherEmailAddress = @newEmailAddress WHERE TeacherId = @teacherId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@newFirstName", newFirstName);
                    command.Parameters.AddWithValue("@newLastName", newLastName);
                    command.Parameters.AddWithValue("@newBirthdate", newBirthdate);
                    command.Parameters.AddWithValue("@newField", newField);
                    command.Parameters.AddWithValue("@newContactNumber", newContactNumber);
                    command.Parameters.AddWithValue("@newEmailAddress", newEmailAddress);
                    command.Parameters.AddWithValue("@teacherId", teacherId);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating teacher: {ex.Message}");
                return 0;
            }
        }
        public int InsertTeacher(string firstName, string lastName, DateTime birthdate, string field,
            int contactNumber, string emailAddress)
        {
            string query = "INSERT INTO Teachers (TeacherFirstName, TeacherLastName, TeacherBirthdate, TeacherField, TeacherContactNumber, TeacherEmailAddress) " +
                           "VALUES (@firstName, @lastName, @birthdate, @field, @contactNumber, @emailAddress); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new teacher into the Teachers table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@birthdate", birthdate);
                    command.Parameters.AddWithValue("@field", field);
                    command.Parameters.AddWithValue("@contactNumber", contactNumber);
                    command.Parameters.AddWithValue("@emailAddress", emailAddress);
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
        }
        public int DeleteTeacher(int teacherId, string firstName, string lastName, DateTime birthdate,
            string field, int contactNumber, string emailAddress)
        {
            string query = "DELETE FROM Teachers WHERE TeacherId = @teacherId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@teacherId", teacherId);
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);
                    command.Parameters.AddWithValue("@birthdate", birthdate);
                    command.Parameters.AddWithValue("@field", field);
                    command.Parameters.AddWithValue("@contactNumber", contactNumber);
                    command.Parameters.AddWithValue("@emailAddress", emailAddress);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting teacher: {ex.Message}");
                return 0;
            }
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
        public int ViewAllSubjects()
        {
            List<Subjects> subjectsList = GetAllSubjects();
            if (subjectsList.Count == 0)
            {
                Console.WriteLine("No subjects found.");
                return 0;
            }
            else
            {
                Console.WriteLine("Subjects List:");
                foreach (Subjects subject in subjectsList)
                {
                    Console.WriteLine($"ID: {subject.SubjectId}, Name: {subject.SubjectName}," +
                        $" Description: {subject.SubjectDescription}, Year Level: {subject.SubjectYearLevel}");
                }
                return subjectsList.Count;
            }
        }
        public int UpdateSubject(int subjectId, string newSubjectName, string newSubjectDescription, int newSubjectYearLevel)
        {
            string query = "UPDATE Subjects SET SubjectName = @newSubjectName, SubjectDescription = @newSubjectDescription, SubjectYearLevel = @newSubjectYearLevel WHERE SubjectId = @subjectId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@newSubjectName", newSubjectName);
                    command.Parameters.AddWithValue("@newSubjectDescription", newSubjectDescription);
                    command.Parameters.AddWithValue("@newSubjectYearLevel", newSubjectYearLevel);
                    command.Parameters.AddWithValue("@subjectId", subjectId);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating subject: {ex.Message}");
                return 0;
            }
        }
        public int InsertSubject(string subjectName, string subjectDescription, int subjectYearLevel)
        {
            string query = "INSERT INTO Subjects (SubjectName, SubjectDescription, SubjectYearLevel) " +
                           "VALUES (@subjectName, @subjectDescription, @subjectYearLevel); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new subject into the Subjects table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectName", subjectName);
                    command.Parameters.AddWithValue("@subjectDescription", subjectDescription);
                    command.Parameters.AddWithValue("@subjectYearLevel", subjectYearLevel);
                    object result = command.ExecuteScalar();
                    return Convert.ToInt32(result);
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
        }
        public int DeleteSubject(int subjectId, string subjectName, string subjectDescription, int subjectYearLevel)
        {
            string query = "DELETE FROM Subjects WHERE SubjectId = @subjectId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectId", subjectId);
                    command.Parameters.AddWithValue("@subjectName", subjectName);
                    command.Parameters.AddWithValue("@subjectDescription", subjectDescription);
                    command.Parameters.AddWithValue("@subjectYearLevel", subjectYearLevel);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting subject: {ex.Message}");
                return 0;
            }
        }

    }
}