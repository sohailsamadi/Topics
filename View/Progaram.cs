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
    internal  class Progaram
    {
        public static StorageManager storageManager;
        public static ConsoleView myconsoleView;
        static void Main(string[] args)
        {
            String? choiceMainMenu = null, choiceTopicMenu = null, choiceStudentMenu = null, choiceTeacherMenu = null, choiceSubjectMenu = null;
            string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentTopics;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            storageManager = new StorageManager(connectionString);
            myconsoleView = new ConsoleView();
            bool exit = false;
            while (!exit)
            {
                //Main menu
                myconsoleView.DisplayMainMenu();
                choiceMainMenu = myconsoleView.GetInput();
                Console.Clear();

                switch (choiceMainMenu)
                {
                    case "1":
                        myconsoleView.DisplayTopicsMenu();
                        choiceTopicMenu = myconsoleView.GetInput();
                        break;
                    case "2":
                        myconsoleView.DisplayStudentsMenu();
                        choiceStudentMenu = myconsoleView.GetInput();
                        break;
                    case "3":
                        myconsoleView.DisplayTeachersMenu();
                        choiceTeacherMenu = myconsoleView.GetInput();
                        break;
                    case "4":
                        myconsoleView.DisplaySubjectsMenu();
                        choiceSubjectMenu = myconsoleView.GetInput();
                        break;
                    case "5":
                        Console.Clear();
                        break;
                }
                // Topics menu
                myconsoleView.DisplayMessage("Select an option: ");


                switch (choiceTopicMenu)
                {
                    case "1":
                        ViewAllTopics();
                        break;
                    case "2":
                        UpdateTopicsName();
                        break;
                    case "3":
                        DeleteTopic();
                        break;
                    case "4":
                        InsertNewTopic();
                        break;
                    case null:
                        break;
                    case "5":
                        Console.Clear();
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                //Students menu



                switch (choiceStudentMenu)
                {
                    case "1":
                        ViewAllStudents();
                        break;
                    case "2":
                        // call the existing method name in this file
                        UpdateStudentsByName();
                        break;
                    case "3":
                        DeleteStudentByID();
                        break;
                    case "4":
                        InsertNewStudents();
                        break;
                    case null:
                        break;
                    case "5":
                        Console.Clear();
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }
                // Teachers menu


                switch (choiceTeacherMenu)
                {
                    case "1":
                        ViewAllTeachers();
                        break;
                    case "2":
                        UpdateTeachers();
                        break;
                    case "3":
                        DeleteTeachersByID();
                        break;
                    case "4":
                        InsertTeachers();
                        break;
                    case null:
                        break;
                    case "5":
                        Console.Clear();
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }
                // Subjects menu


                switch (choiceSubjectMenu)
                {
                    case "1":
                        ViewAllSubjects();
                        break;
                    case "2":
                        UpdateSubjects();
                        break;
                    case "3":
                        DeleteSubjectsByID();
                        break;
                    case "4":
                        InsertSubjects();
                        break;
                    case "5":
                        assignSubjectToTeacher();
                        break;
                     case "6":
                        assignSubjectToStudent();
                        break;
                        case "7":
                        ViewTeachersasignedToSubject();
                        break;
                        case "8":
                        viewStudentassignedToSubject();
                        break;
                    case null:
                        break;
                    case "9":
                        Console.Clear();
                        break;
                    default:
                        myconsoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }
                Console.WriteLine("Please press any key to continue...");
                Console.ReadKey();
                Console.Clear();
                choiceMainMenu = null;
                choiceTopicMenu = null;
                choiceStudentMenu = null;
                choiceTeacherMenu = null;
                choiceSubjectMenu = null;
            }// end while
        }

        private static void viewStudentassignedToSubject()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the subject ID to view assigned students:");
            int subjectID = myconsoleView.GetIntInput();
            List<Students> studentsList = storageManager.GetStudentsAssignedToSubject(subjectID);
            myconsoleView.DisplayStudents(studentsList);
        }

        private static void ViewTeachersasignedToSubject()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the subject ID to view assigned teachers:");
            int subjectID = myconsoleView.GetIntInput();
            List<Teachers> teachersList = storageManager.GetTeachersAssignedToSubject(subjectID);
            myconsoleView.DisplayTeachers(teachersList);
        }

        private static void assignSubjectToStudent()
        {
          ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the subject ID to assign:");
            int subjectID = myconsoleView.GetIntInput();
            Console.Clear();
            ViewAllStudents();
            myconsoleView.DisplayMessage("Subject ID selected: " + subjectID);
            myconsoleView.DisplayMessage("Enter the student ID to assign:");
            int studentID = myconsoleView.GetIntInput();
            int rowsAffected = storageManager.InsertSubjecttoStudent(studentID, subjectID);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }

        private static void assignSubjectToTeacher()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the subject ID to assign:");
            int subjectID = myconsoleView.GetIntInput();
            Console.Clear();
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Subject ID selected: " + subjectID);
            myconsoleView.DisplayMessage("Enter the teacher ID to assign:");
            int teacherID = myconsoleView.GetIntInput();
            int rowsAffected = storageManager.InsertSubjecttoTeacher(teacherID,subjectID);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}"); 

        }

        private static void ViewAllTopics()
        {
            List<Model.TopicForSubjects> topicsList = storageManager.GetAllTopics();
            myconsoleView.DisplayTopics(topicsList);
        }
        private static void UpdateTopicsName()
        {
            ViewAllTopics();
            myconsoleView.DisplayMessage("Enter topic's ID to update:");
            int topicID = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter topic's new description:");
            string TopicDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter topic's new level:");
            int TopicLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter topic's new subject:");
            int TopicSubject = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter topic's new pages:");
            int TopicPages = myconsoleView.GetIntInput();
            int rowsAffected = storageManager.UpdateTopic(topicID, TopicDescription, TopicLevel, TopicSubject, TopicPages);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertNewTopic()
        {
            
            myconsoleView.DisplayMessage("Enter new topic's description:");
            string description = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new topic's level:");
            int topicLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new topic's subject:");
            string topicSubject = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new topic's pages:");
            int topicPages = myconsoleView.GetIntInput();
            int generatedID = storageManager.InsertTopic( description, topicLevel, topicSubject, topicPages);
            myconsoleView.DisplayMessage($"Topic inserted. Generated ID: {generatedID}");
        }


        private static void DeleteTopic()
        {
            ViewAllTopics();
            int rowsAffected;
           myconsoleView.DisplayMessage("Enter topic ID to delete:");
            int topicId = myconsoleView.GetIntInput();
           

            try
            {
                rowsAffected = storageManager.DeleteTopic(topicId);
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
            myconsoleView.DisplayMessage("Enter student's ID to update:");
            int studentId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's first name to update:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's last name to update:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's age to update:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's birth date (yyyy-MM-dd) to update:");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's gender to update:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's year level to update:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's contact number (digits only) to update:");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's email address to update:");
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
            ViewAllStudents();
            myconsoleView.DisplayMessage("Enter new student's first name to insert:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student's last name to insert:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student's age to insert:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student's birth date (yyyy-MM-dd) to insert:");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter new student's gender to insert:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new student's year level to insert:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student's contact number (digits only) to insert:");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter new student's email address to insert:");
            string emailAddress = myconsoleView.GetInput();

            int generatedID = storageManager.InsertStudent(
                firstName,
                lastName,
                age,
                birthDate,
                gender,
                yearLevel,
                contactNumber,
                emailAddress
            );

            myconsoleView.DisplayMessage($"Student inserted. Generated ID: {generatedID}");
        }
        private static void DeleteStudentByID()
        {
            ViewAllStudents();
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter student's ID to delete:");
            int studentID = myconsoleView.GetIntInput();

            try
            {
                rowsAffected = storageManager.DeleteStudent(studentID);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                            
                    myconsoleView.DisplayMessage($"No student found with that StudentID'{studentID}'");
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
            myconsoleView.DisplayMessage("Enter teacher's ID to update:");
            int teacherId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter teachers's firstname to update:");
            string newFirstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's lastname to update:");
            string newLastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's birthdate to update:");
            DateTime newBirthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter teachers's field to update:");
            string newField = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's contact number to update:");
            int newContactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter teachers's email address to update:");
            string newEmailAddress = myconsoleView.GetInput();
            int rowsAffected = storageManager.UpdateTeacher(teacherId, newFirstName, newLastName, newBirthdate, newField, newContactNumber, newEmailAddress);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void DeleteTeachersByID()
        {
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Enter the teacher's ID to delete:");
            int teacherID = myconsoleView.GetIntInput();
            int rowsAffected;

            try
            {
                rowsAffected = storageManager.DeleteTeacherByID(teacherID);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No teacher found with ID '{teacherID}'");
                    //$",no teacher found with first name '{firstName}' and last name '{lastName}' no teacher found with birthdate '{birthdate}' no teacher found with field" +
                    //$" '{field}' no teacher found with contact number '{contactNumber}' no teacher found with email address '{emailAddress}'.");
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
        private static void InsertTeachers()
        {
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Enter new teacher's firstname to insert:");
            string teacherName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher's lastname to insert:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher's contactnumber to insert:");
            int contactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new teacher's birthdate to insert:");
            DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter new teacher's email address to insert:");
            string emailAddress = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new teacher's field to insert:");
            string field = myconsoleView.GetInput();
            int generatedID = storageManager.InsertTeacher(teacherName, firstName, birthdate, field, contactNumber, emailAddress);
            myconsoleView.DisplayMessage($"Teacher inserted. Generated ID: {generatedID}");
        }
        private static void ViewAllSubjects()
        {
            List<Subjects> subjectsList = storageManager.GetAllSubjects();
            myconsoleView.DisplaySubjects(subjectsList);
        }
        private static void UpdateSubjects()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter subject's ID to update:");
            int subjectID = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter subject's name to update:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter subject's description to update:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter subject's level to update:");
            string subjectLevel = myconsoleView.GetInput();
            int rowsAffected = storageManager.UpdateSubject(subjectID, subjectName, subjectDescription, subjectLevel);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertSubjects()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the new subject's name to insert:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject's description to insert:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject's level to insert:");
            int subjectLevel = myconsoleView.GetIntInput();
            int generatedID = storageManager.InsertSubject(subjectName, subjectDescription, subjectLevel);
            myconsoleView.DisplayMessage($"Subject inserted. Generated ID: {generatedID}");
        }
        private static void DeleteSubjectsByID()
        {
            ViewAllSubjects();
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the ID of the subject to delete:");
            int subjectID = myconsoleView.GetIntInput();
            try
            {
                rowsAffected = storageManager.DeleteSubject(subjectID);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No subject found with that ID '{subjectID}'.");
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
