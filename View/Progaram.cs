using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Topics.Controller;
using Microsoft.Data.SqlClient;
using Topics.Model;

namespace Topics.View
{
    public class Progaram
    {
        public static StorageManager storageManager;
        public static ConsoleView myconsoleView;
        static void Main(string[] args)
        {
            string connectionString = "Data Source=DESKTOP-0F7J9G3;Initial Catalog=Topics;Integrated Security=True";
            storageManager = new StorageManager(connectionString);
            myconsoleView = new ConsoleView();
            bool exit = false;
            while (!exit)
            {
                // Topics menu
                myconsoleView.DisplayTopicsMenu();
                string choice = myconsoleView.GetInput();

                switch (choice)
                {
                    case "1":
                        ViewAllTopics(storageManager);
                        break;
                    case "2":
                        UpdateTopicsName();
                        break;
                    case "3":
                        InserNewTopics();
                        break;
                    case "5":
                        DeleteTopicsByName();
                        //need to ensure that cannot delete if the link to an exissting
                        //relationships and catches errors.
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Students menu
                myconsoleView.DisplayStudentsMenu();
                myconsoleView.DisplayMessage("Select an option: ");
                string choice1 = myconsoleView.GetInput() ;
                switch (choice1)
                {
                    case "1":
                        ViewAllStudents();
                        break;
                    case "2":
                        // call the existing method name in this file
                        UpdateStudentsByName();
                        break;
                    case "3":
                        InsertNewStudents();
                        break;
                    case "4":
                        DeleteStudent();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Teachers menu
                myconsoleView.DisplayTeachersMenu();
                myconsoleView.DisplayMessage("Select an option: ");
                string choice2 = myconsoleView.GetInput();
                switch (choice2)
                {
                    case "1":
                        ViewAllTeachers();
                        break;
                    case "2":
                        UpdateTeachers();
                        break;
                    case "3":
                        InsertTeachers();
                        break;
                    case "4":
                        DeleteTeachers();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Subjects menu
                myconsoleView.DisplaySubjectsMenu();
                myconsoleView.DisplayMessage("Select an option: ");
                string choice3 = myconsoleView.GetInput();
                switch (choice3)
                {
                    case "1":
                        ViewAllSubjects();
                        break;
                    case "2":
                        UpdateSubjects();
                        break;
                    case "3":
                        InsertSubjects();
                        break;
                    case "4":
                        DeleteSubjects();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }
            } // end while

            storageManager.CloseConnection();
        }
        private static void ViewAllTopics(StorageManager storageManager)
        {
            List<Model.TopicForSubjects> topicsList = storageManager.GetAllTopics();
            myconsoleView.DisplayTopics(topicsList);
        }
        private static void UpdateTopicsName()
        {
            ViewAllTopics(storageManager);
            myconsoleView.DisplayMessage("enter topic id to update:");
            int topicId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new topic name:");
            string TopicName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new topic description:");
            string TopicDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new topic level:");
            int TopicLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new topic subject:");
            string TopicSubject = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new topic pages:");
            int TopicPages = myconsoleView.GetIntInput();
            int rowsAffected = storageManager.UpdateTopic(topicId, TopicName, TopicDescription, TopicLevel, TopicSubject, TopicPages);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InserNewTopics()
        {
            
            myconsoleView.DisplayMessage("Enter the new topic name:");
            string topicName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic description:");
            string description = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic level:");
            int topicLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter topic subject:");
            string topicSubject = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic pages:");
            int topicPages = myconsoleView.GetIntInput();
            int generatedId = storageManager.InsertTopic(topicName, description, topicLevel, topicSubject, topicPages);
            myconsoleView.DisplayMessage($"Topic inserted. Generated ID: {generatedId}");
        }


        private static void DeleteTopicsByName()
        {
            ViewAllTopics(storageManager);
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the topic to delete:");
            string topicName = myconsoleView.GetInput();            

            // collect the additional parameters required by StorageManager.DeleteTopic
            myconsoleView.DisplayMessage("Enter topic description:");
            string topicDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic level:");
            int topicLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter topic subject:");
            string topicSubject = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic pages:");
            int topicPages = myconsoleView.GetIntInput();

            try
            {
                rowsAffected = storageManager.DeleteTopic(topicName, topicDescription, topicLevel, topicSubject, topicPages);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No topic found matching the provided details.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    myconsoleView.DisplayMessage("Cannot delete topic because it is referenced by existing records.");
                }
                else
                {
                    myconsoleView.DisplayMessage($"SQL Error occurred while deleting topic: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                myconsoleView.DisplayMessage($"Database error occurred while deleting topic: {ex.Message}");
            }
            catch (Exception ex)
            {
                myconsoleView.DisplayMessage($"Error occurred while deleting topic: {ex.Message}");
                Console.ReadLine();
            }

        }
        private static void ViewAllStudents()
        {
            List<Students> studentsList = storageManager.GetAllStudents();  
            myconsoleView.DisplayStudents(studentsList);
        }
        private static void UpdateStudentsByName()
        {
            ViewAllStudents();
            myconsoleView.DisplayMessage("Enter student id to update:");
            int studentId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student first name:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student age:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student birth date (yyyy-MM-dd):");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter new student gender:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student year level:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student contact number (digits only):");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter new student email address:");
            string emailAddress = myconsoleView.GetInput();

            int rowsAffected = storageManager.UpdateStudent(
                studentId,
                firstName,
                lastName,
                age,
                birthDate,
                gender,
                yearLevel,
                contactNumber,
                emailAddress
            );

            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }  
        private static void InsertNewStudents()
        {
            myconsoleView.DisplayMessage("Enter student's first name:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's age:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's birth date (yyyy-MM-dd):");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's gender:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's year level:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's contact number (digits only):");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's email address:");
            string emailAddress = myconsoleView.GetInput();

            int generatedId = storageManager.InsertStudent(
                firstName,
                lastName,
                age,
                birthDate,
                gender,
                yearLevel,
                contactNumber,
                emailAddress
            );

            myconsoleView.DisplayMessage($"Student inserted. Generated ID: {generatedId}");
        }
        private static void DeleteStudent()
        {
            ViewAllStudents();
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the ID of the student to delete:");
            int studentId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the student's first name:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the student's last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the student's age:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the student's birthdate (yyyy-MM-dd):");
            DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter the student's gender:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the student's year level:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the student's contact number:");
            long contactNumber = myconsoleView.GetLongInput();
            myconsoleView.DisplayMessage("Enter the student's email address:");
            string emailAddress = myconsoleView.GetInput();

            try
            {
                rowsAffected = storageManager.DeleteStudent(
                    studentId,
                    firstName,
                    lastName,
                    age,
                    birthdate,
                    gender,
                    yearLevel,
                    contactNumber,
                    emailAddress
                );

                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {

                }
                {
                    myconsoleView.DisplayMessage($"No student found with that ID '{studentId}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    myconsoleView.DisplayMessage("Cannot delete student because it is referenced by existing products.");
                }
                else
                {
                    myconsoleView.DisplayMessage($"SQL Error occurred while deleting student: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                myconsoleView.DisplayMessage($"Database error occurred while deleting student: {ex.Message}");
            }
            catch (Exception ex)
            {
                myconsoleView.DisplayMessage($"Error occurred while deleting student: {ex.Message}");
                Console.ReadLine();
            }
        }
        private static void ViewAllTeachers()
        {
            List<Teachers> teachersList = storageManager.GetAllTeachers();
            myconsoleView.DisplayTeachers(teachersList);
        }
        private static void UpdateTeachers()
        {
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Enter teacher id to update:");
            int teacherId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new teacher firstname:");
            string newFirstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher lastname:");
            string newLastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher birthdate:");
            DateTime newBirthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter new teacher field:");
            string newField = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher contact number:");
            int newContactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new teacher email address:");
            string newEmailAddress = myconsoleView.GetInput();
            int rowsAffected = storageManager.UpdateTeacher(teacherId, newFirstName, newLastName, newBirthdate, newField, newContactNumber, newEmailAddress);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertTeachers()
        {
            myconsoleView .DisplayMessage("Enter the new teacher id:");
            int teacherId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the new teacher firstname:");
            string teacherName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new teacher lastname:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new teacher contactnumber:");
            int contactNumber = myconsoleView.GetIntInput();
            myconsoleView .DisplayMessage("Enter the new teacher birthdate:");
            DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter the new teacher emailAddress:");
            string emailAddress = myconsoleView.GetInput();
            myconsoleView. DisplayMessage("Enter the new teacher field:");
            string field = myconsoleView.GetInput();
            int generatedId = storageManager.InsertTeacher(teacherName, firstName, birthdate, field, contactNumber, emailAddress);
            myconsoleView.DisplayMessage($"Teacher inserted. Generated ID: {generatedId}");
        }
        private static void DeleteTeachers()
        {
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Enter the teacher's ID:");
            int teacherId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the teacher's first name:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the teacher's last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the teacher's birthdate (yyyy-MM-dd):");
            DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter the teacher's field:");
            string field = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the teacher's contact number:");
            int contactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the teacher's email address:");
            string emailAddress = myconsoleView.GetInput();
            int rowsAffected;
            try
            {
                rowsAffected = storageManager.DeleteTeacher(teacherId, firstName, lastName, birthdate, field, contactNumber, emailAddress);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No teacher found with ID '{teacherId}' no teacher found with first name" +
                        $" '{firstName}' and last name '{lastName}' no teacher found with birthdate '{birthdate}' no teacher found with field" +
                        $" '{field}' no teacher found with contact number '{contactNumber}' no teacher found with email address '{emailAddress}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    myconsoleView.DisplayMessage("Cannot delete teacher because it is referenced by existing products.");
                }
                else
                {
                    myconsoleView.DisplayMessage($"SQL Error occurred while deleting teacher: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                myconsoleView.DisplayMessage($"Database error occurred while deleting teacher: {ex.Message}");
            }
            catch (Exception ex)
            {
                myconsoleView.DisplayMessage($"Error occurred while deleting teacher: {ex.Message}");
                Console.ReadLine();
            }
        }
        private static void ViewAllSubjects()
        {
            List<Subjects> subjectsList = storageManager.GetAllSubjects();
            myconsoleView.DisplaySubjects(subjectsList);
        }
        private static void UpdateSubjects()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter subject id to update:");
            int subjectId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new subject name:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new subject description:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new subject year level:");
            int subjectYearLevel = myconsoleView.GetIntInput();
            int rowsAffected = storageManager.UpdateSubject(subjectId, subjectName, subjectDescription, subjectYearLevel);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertSubjects()
        { 
            myconsoleView.DisplayMessage("Enter the new subject name:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject description:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject year level:");
            int subjectYearLevel = myconsoleView.GetIntInput();
            int generatedId = storageManager.InsertSubject(subjectName, subjectDescription, subjectYearLevel);
            myconsoleView.DisplayMessage($"Subject inserted. Generated ID: {generatedId}");
        }
        private static void DeleteSubjects()
        {
            ViewAllSubjects();
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the subject to delete:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the subject description:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the subject year level:");
            int subjectYearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter the subject ID:");
            int subjectId = myconsoleView.GetIntInput();

            try
            {
                rowsAffected = storageManager.DeleteSubject(subjectId, subjectName, subjectDescription, subjectYearLevel);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No subject found with that name '{subjectName}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    myconsoleView.DisplayMessage("Cannot delete subject because it is referenced by existing products.");
                }
                else
                {
                    myconsoleView.DisplayMessage($"SQL Error occurred while deleting subject: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                myconsoleView.DisplayMessage($"Database error occurred while deleting subject: {ex.Message}");
            }
            catch (Exception ex)
            {
                myconsoleView.DisplayMessage($"Error occurred while deleting subject: {ex.Message}");
                Console.ReadLine();
            }
        }
    }    

}
