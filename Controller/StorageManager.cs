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

                if (e.Message.Contains("attach as auto-named database.")) ;   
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
            string query = "SELECT * FROM dbo.Student";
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
                                student.studentID = reader.GetInt32(0);
                                student.studentFirstName = reader.GetString(1);
                                student.studentLastName = reader.GetString(2);
                                student.studentAge = reader.GetInt32(3);
                                student.studentBirthDate = reader.GetDateTime(4);
                                student.studentGender = reader.GetString(5);
                                student.studentYearLevel = reader.GetInt32(6);
                                student.studentContactNumber = reader.GetString(7);
                                student.studentEmailAddress = reader.GetString(8);
                            }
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
                    Console.WriteLine($"ID: {student.studentID}, First Name: {student.studentFirstName}," +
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
            string query = "UPDATE dbo.Student SET Firstname = @newFirstName, LastName" +
                " = @newLastName,Age = @newAge, BirthDate = @newBirthDate, Gender" +
                " = @newGender, YearLevel = @newYearLevel, ContactNumber = @newContactNumber, EmailAddress = @newEmailAddress WHERE studentId = @studentId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@studentId", studentId);
                    command.Parameters.AddWithValue("@newFirstName", newFirstName);
                    command.Parameters.AddWithValue("@newLastName", newLastName);
                    command.Parameters.AddWithValue("@newAge", newAge);
                    command.Parameters.AddWithValue("@newBirthDate", newBirthDate);
                    command.Parameters.AddWithValue("@newGender", newGender);
                    command.Parameters.AddWithValue("@newYearLevel", newYearLevel);
                    command.Parameters.AddWithValue("@newContactNumber", newContactNumber);
                    command.Parameters.AddWithValue("@newEmailAddress", newEmailAddress);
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
            string query = "INSERT INTO dbo.Student (Firstname, LastName, Age, BirthDate,Gender,YearLevel, ContactNumber, EmailAddress) " +
                           "VALUES (@firstName, @lastName, @age, @birthDate, @gender, @yearLevel, @contactNumber, @emailAddress); " +
                           "SELECT SCOPE_IDENTITY();"; 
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
        public int DeleteStudent(int studentId)
        {
            string query = "DELETE FROM dbo.Student WHERE studentId = @studentId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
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
                Console.WriteLine($"Error deleting student: {ex.Message}");
                return 0;
            }
        }  
        public List<Model.TopicForSubjects> GetAllTopics()
        {
            List<Model.TopicForSubjects> topicsList = new List<Model.TopicForSubjects>();
            string query = "SELECT * FROM dbo.Topic";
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
                                TopicID = reader.GetInt32(0),
                                TopicDescription = reader.GetString(1),
                                TopicSubject = reader.GetInt32(2),
                                Level = reader.GetInt16(3),
                                TopicPages = reader.GetInt16(4)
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
                    Console.WriteLine($" Level: {topic.Level}, Description: {topic.TopicDescription}," +
                        $" Subject: {topic.TopicSubject}, Pages: {topic.TopicPages}");
                }
                return topicsList.Count;
            }
        }
        public int UpdateTopic( int topicId, string newTopicDescription, int newTopicLevel, int newTopicSubject, int newTopicPages)
        {
            string query = "UPDATE dbo.Topic SET Description = @newTopicDescription, Level = @newTopicLevel, TopicSubject = @newTopicSubject, Pages = @newTopicPages WHERE topicId = @topicId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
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
        public int InsertTopic(string description, int topicLevel, string topicSubject, int topicPages)
        {
            string query = "INSERT INTO dbo.Topic (Description, Level, TopicSubject, Pages) " +
                           "VALUES (@topicDescription, @topicLevel, @topicSubject, @topicPages); " +
                           "SELECT SCOPE_IDENTITY();"; 
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@topicDescription", description);
                    command.Parameters.AddWithValue("@topicLevel", topicLevel);
                    command.Parameters.AddWithValue("@topicSubject", topicSubject);
                    command.Parameters.AddWithValue("@topicPages", topicPages);
                    object result = command.ExecuteScalar(); 
                    return Convert.ToInt32(result); 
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
        public int DeleteTopic(int TopicID)
        {
            string query = "DELETE FROM Topic WHERE dbo.Topic.TopicID=@TopicID ";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@TopicID", TopicID);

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
            string query = "SELECT * FROM dbo.Teacher";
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
                                TeacherID = reader.GetInt32(0),
                                TeacherFirstName = reader.GetString(1),
                                TeacherLastName = reader.GetString(2),
                                TeacherBirthdate = reader.GetDateTime(3),
                                TeacherField = reader.GetString(4),
                                TeacherContactNumber = reader.GetString(5),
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
                    Console.WriteLine($"ID: {teacher.TeacherID}, First Name: {teacher.TeacherFirstName}," +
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
            string query = "UPDATE dbo.Teacher SET FirstName = @newFirstName, LastName = @newLastName, Birthdate = @newBirthdate, Field = @newField, ContactNumber = @newContactNumber, EmailAddress = @newEmailAddress WHERE TeacherId = @teacherId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@teacherId", teacherId);
                    command.Parameters.AddWithValue("@newFirstName", newFirstName);
                    command.Parameters.AddWithValue("@newLastName", newLastName);
                    command.Parameters.AddWithValue("@newBirthdate", newBirthdate);
                    command.Parameters.AddWithValue("@newField", newField);
                    command.Parameters.AddWithValue("@newContactNumber", newContactNumber);
                    command.Parameters.AddWithValue("@newEmailAddress", newEmailAddress);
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
            string query = "INSERT INTO dbo.Teacher (FirstName, LastName, Birthdate, Field, ContactNumber, EmailAddress) " +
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
        public int DeleteTeacherByID(int teacherID)
        {
            string query = "DELETE FROM dbo.Teacher WHERE TeacherId = @teacherId";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@teacherId", teacherID);
                    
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
            string query = "SELECT * FROM dbo.Subjects";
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
                                SubjectID = reader.GetInt32(0),
                                SubjectName = reader.GetString(1),
                                SubjectDescription = reader.GetString(2),
                                SubjectLevel = reader.GetString(3)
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
                    Console.WriteLine($"ID: {subject.SubjectID}, Name: {subject.SubjectName}," +
                        $" Description: {subject.SubjectDescription}, Level: {subject.SubjectLevel}");
                }
                return subjectsList.Count;
            }
        }
        public int UpdateSubject(int subjectID, string newSubjectName, string newSubjectDescription, string newSubjectLevel)
        {
            string query = "UPDATE dbo.Subjects SET SubjectName = @newSubjectName,Description = @newSubjectDescription,Level = @newSubjectLevel WHERE SubjectID = @subjectID";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectID", subjectID);
                    command.Parameters.AddWithValue("@newSubjectName", newSubjectName);
                    command.Parameters.AddWithValue("@newSubjectDescription", newSubjectDescription);
                    command.Parameters.AddWithValue("@newSubjectLevel", newSubjectLevel);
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
        public int InsertSubject(string subjectName, string subjectDescription, int subjectLevel)
        {
            string query = "INSERT INTO dbo.Subjects (SubjectName, Description, Level) " +
                           "VALUES (@subjectName, @subjectDescription, @subjectLevel); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new subject into the Subjects table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectName", subjectName);
                    command.Parameters.AddWithValue("@subjectDescription", subjectDescription);
                    command.Parameters.AddWithValue("@subjectLevel", subjectLevel);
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
        public int DeleteSubject(int subjectID)
        {
            string query = "DELETE FROM Subjects WHERE SubjectID = @subjectID";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectID", subjectID);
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
      public int InsertSubjecttoTeacher(int teacherID, int subjectID)
        {
            string query = "INSERT INTO dbo.TeacherSubject (TeacherID, SubjectID) " +
                           "VALUES (@teacherID, @subjectID); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new record into the TeacherSubject table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@teacherID", teacherID);
                    command.Parameters.AddWithValue("@subjectID", subjectID);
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
        public int InsertSubjecttoStudent(int studentID, int subjectID)
        {
            string query = "INSERT INTO dbo.StudentSubject (StudentID, SubjectID) " +
                           "VALUES (@studentID, @subjectID); " +
                           "SELECT SCOPE_IDENTITY();"; // This query inserts a new record into the StudentSubject table and retrieves the generated ID.
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@studentID", studentID);
                    command.Parameters.AddWithValue("@subjectID", subjectID);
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
        public List<Teachers> GetTeachersAssignedToSubject(int subjectID)
        {
            List<Teachers> teachersList = new List<Teachers>();
            string query = "SELECT t.TeacherID, t.FirstName, t.LastName, t.Birthdate, t.Field, t.ContactNumber, t.EmailAddress " +
                           "FROM dbo.Teacher t ,dbo.Subjects s,dbo.TeacherSubject ts " +
                           "WHERE ts.TeacherID = t.TeacherID AND s.SubjectID = ts.SubjectID AND s.SubjectID = @subjectID";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectID", subjectID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Teachers teacher = new Teachers()
                            {
                                TeacherID = reader.GetInt32(0),
                                TeacherFirstName = reader.GetString(1),
                                TeacherLastName = reader.GetString(2),
                                TeacherBirthdate = reader.GetDateTime(3),
                                TeacherField = reader.GetString(4),
                                TeacherContactNumber = reader.GetString(5),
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
                Console.WriteLine($"Error retrieving teachers assigned to subject: {ex.Message}");
            }
            return teachersList;
        }
        public List<Students> GetStudentsAssignedToSubject(int subjectID)
        {
            List<Students> studentsList = new List<Students>();
            string query = "SELECT  s.studentID, s.FirstName, s.LastName, s.Age, s.BirthDate, s.Gender, s.YearLevel, s.ContactNumber, s.EmailAddress " +
                           "FROM dbo.Student s, dbo.StudentSubject ss, dbo.Subjects sub " +
                            "WHERE ss.SubjectID = @subjectID AND ss.StudentID = s.studentID AND ss.SubjectID = sub.SubjectID";
            try
            {
                using (SqlCommand command = new SqlCommand(query, conn))
                {
                    command.Parameters.AddWithValue("@subjectID", subjectID);
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Students student = new Students()
                            {
                                studentID = reader.GetInt32(0),
                                studentFirstName = reader.GetString(1),
                                studentLastName = reader.GetString(2),
                                studentAge = reader.GetInt32(3),
                                studentBirthDate = reader.GetDateTime(4),
                                studentGender = reader.GetString(5),
                                studentYearLevel = reader.GetInt32(6),
                                studentContactNumber = reader.GetString(7),
                                studentEmailAddress = reader.GetString(8)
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
                Console.WriteLine($"Error retrieving students assigned to subject: {ex.Message}");
            }
            return studentsList;
        }
    }
}