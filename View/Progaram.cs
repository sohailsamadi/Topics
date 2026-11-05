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
                        exit = true;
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
                        exit = true;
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
                        exit = true;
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
                    case null:
                        break;
                    case "5":
                        exit = true;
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
            ViewAllTopics();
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
           myconsoleView.DisplayMessage("Enter topics's ID to delete:");
            int topicId = myconsoleView.GetIntInput();
            // collect the additional parameters required by StorageManager.DeleteTopic
            //myconsoleView.DisplayMessage("Enter topic's description:");
            //string topicDescription = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter topic's level:");
            //int topicLevel = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter topic's subject:");
            //string topicSubject = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter topic's pages:");
            //int topicPages = myconsoleView.GetIntInput();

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
            myconsoleView.DisplayMessage("Enter student's new last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's new age:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's new birth date (yyyy-MM-dd):");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's new gender:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's new year level:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's new contact number (digits only):");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Update cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's new email address:");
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
            myconsoleView.DisplayMessage("Enter student's new first name:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's new last name:");
            string lastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's new age:");
            int age = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's new birth date (yyyy-MM-dd):");
            string birthInput = myconsoleView.GetInput();
            if (!DateTime.TryParse(birthInput, out DateTime birthDate))
            {
                myconsoleView.DisplayMessage("Invalid date format. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's new gender:");
            string gender = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter student's new year level:");
            int yearLevel = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter student's new contact number (digits only):");
            string contactInput = myconsoleView.GetInput();
            if (!long.TryParse(contactInput, out long contactNumber))
            {
                myconsoleView.DisplayMessage("Invalid contact number. Insert cancelled.");
                return;
            }

            myconsoleView.DisplayMessage("Enter student's new email address:");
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
            //myconsoleView.DisplayMessage("Enter student's last name:");
            //string lastName = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter student's age:");
            //int age = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter student's birthdate (yyyy-MM-dd):");
            //DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            //myconsoleView.DisplayMessage("Enter student's gender:");
            //string gender = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter student's year level:");
            //int yearLevel = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter student's contact number:");
            //long contactNumber = myconsoleView.GetLongInput();
            //myconsoleView.DisplayMessage("Enter student's email address:");
            //string emailAddress = myconsoleView.GetInput();

            try
            {
                rowsAffected = storageManager.DeleteStudent(studentID);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {

                }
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
            myconsoleView.DisplayMessage("Enter teachers's new firstname to update:");
            string newFirstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's new lastname to update:");
            string newLastName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's new birthdate to update:");
            DateTime newBirthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter teachers's new field to update:");
            string newField = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teachers's new contact number to update:");
            int newContactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter teachers's new email address to update:");
            string newEmailAddress = myconsoleView.GetInput();
            int rowsAffected = storageManager.UpdateTeacher(teacherId, newFirstName, newLastName, newBirthdate, newField, newContactNumber, newEmailAddress);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void DeleteTeachersByID()
        {
            ViewAllTeachers();
            myconsoleView.DisplayMessage("Enter the teacher's ID to delete:");
            int teacherID = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter the teacher's first name:");
            //string firstName = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter the teacher's last name:");
            //string lastName = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter the teacher's birthdate (yyyy-MM-dd):");
            //DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            //myconsoleView.DisplayMessage("Enter the teacher's field:");
            //string field = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter the teacher's contact number:");
            //int contactNumber = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter the teacher's email address:");
            //string emailAddress = myconsoleView.GetInput();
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
            myconsoleView.DisplayMessage("Enter teacher's new firstname to insert:");
            string teacherName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teacher's new lastname:");
            string firstName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teacher's new contactnumber:");
            int contactNumber = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter teacher's new birthdate:");
            DateTime birthdate = DateTime.Parse(myconsoleView.GetInput());
            myconsoleView.DisplayMessage("Enter teacher's new email address:");
            string emailAddress = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter teacher's new field:");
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
            myconsoleView.DisplayMessage("Enter new subject name:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new subject description:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter new subject year level:");
            string subjectYearLevel = myconsoleView.GetInput();
            int rowsAffected = storageManager.UpdateSubject( subjectName, subjectDescription, subjectYearLevel);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertSubjects()
        {
            ViewAllSubjects();
            myconsoleView.DisplayMessage("Enter the new subject name:");
            string subjectName = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject description:");
            string subjectDescription = myconsoleView.GetInput();
            myconsoleView.DisplayMessage("Enter the new subject year level:");
            int subjectYearLevel = myconsoleView.GetIntInput();
            int generatedID = storageManager.InsertSubject(subjectName, subjectDescription, subjectYearLevel);
            myconsoleView.DisplayMessage($"Subject inserted. Generated ID: {generatedID}");
        }
        private static void DeleteSubjectsByID()
        {
            ViewAllSubjects();
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the ID of the subject to delete:");
            int subjectID = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter the subject description:");
            //string subjectDescription = myconsoleView.GetInput();
            //myconsoleView.DisplayMessage("Enter the subject year level:");
            //int subjectYearLevel = myconsoleView.GetIntInput();
            //myconsoleView.DisplayMessage("Enter the subject ID:");
            //int subjectID = myconsoleView.GetIntInput();

            try
            {
                rowsAffected = storageManager.DeleteSubject(subjectID, "" /*subjectName*/, "" /*subjectDescription*/, 0 /*subjectYearLevel*/);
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
