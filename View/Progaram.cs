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
        public static ConsoleView consoleView;
        static void Main(string[] args)
        {
            string connectionString = "Data Source=DESKTOP-0F7J9G3;Initial Catalog=Topics;Integrated Security=True";
            storageManager = new StorageManager(connectionString);
            consoleView = new ConsoleView();
            bool exit = false;
            while (!exit)
            {
                // Topics menu
                consoleView.DisplayTopicsMenu();
                string choice = consoleView.GetInput();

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
                        consoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Students menu
                consoleView.DisplayStudentsMenu();
                string choice1 = consoleView.GetInput("Select an option: ");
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
                        DeleteStudentsByName();
                        break;
                    case "5":
                        exit = true;
                        break;
                    default:
                        consoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Teachers menu
                consoleView.DisplayTeachersMenu();
                string choice2 = consoleView.GetInput("Select an option: ");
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
                        consoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }

                if (exit) break;

                // Subjects menu
                consoleView.DisplaySubjectsMenu();
                string choice3 = consoleView.GetInput("Select an option: ");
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
                        consoleView.DisplayMessage("Invalid option. Please try again.");
                        break;
                }
            } // end while

            storageManager.CloseConnection();
        }
        private static void ViewAllTopics(StorageManager storageManager)
        {
            List<TopicForSubjects> topicsList = storageManager.AllTopics;
            consoleView.DisplayTopics(topicsList);
        }
        private static void UpdateTopicsName()
        {
            consoleView.DisplayMessage("enter topic id to update:");
            int topicId = consoleView.GetIntInput();
            consoleView.DisplayMessage("Enter new topic name:");
            string TopicName = consoleView.GetInput("Topic Name: ");
            int rowsAffected = storageManager.UpdateTopic(topicId, TopicName);
            consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InserNewTopics()
        {
            consoleView.DisplayMessage("Enter the new topic name:");
            string topicName = consoleView.GetInput("Enter topic name: ");
            int generatedId = storageManager.InsertTopic(topicName);
            consoleView.DisplayMessage($"Topic inserted. Generated ID: {generatedId}");
        }


        private static void DeleteTopicsByName()
        {
            int rowsAffected;
            consoleView.DisplayMessage("Enter the name of the topic to delete:");
            string topicName = consoleView.GetInput("Topic name: ");

            try
            {
                rowsAffected = storageManager.DeleteTopicByName(topicName);
                if (rowsAffected > 0)
                {
                    consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    consoleView.DisplayMessage($"No topic found with that name '{topicName}'.");
                }

            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    consoleView.DisplayMessage("Cannot delete topic because it is referenced by existing products.");
                }
                else
                {
                    consoleView.DisplayMessage($"SQL Error occurred while deleting topic: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                consoleView.DisplayMessage($"Database error occurred while deleting topic: {ex.Message}");
            }
            catch (Exception ex)
            {
                consoleView.DisplayMessage($"Error occurred while deleting topic: {ex.Message}");

                Console.ReadLine();
            }

        }
        private static void ViewAllStudents()
        {
            List<Students> studentsList = storageManager.AllStudents;
            consoleView.DisplayStudents(studentsList);
        }
        private static void UpdateStudentsByName()
        {
            consoleView.DisplayMessage("Enter student id to update:");
            int studentId = consoleView.GetIntInput();
            consoleView.DisplayMessage("Enter new student name:");
            string studentName = consoleView.GetInput("Student Name: ");
            int rowsAffected = storageManager.UpdateStudent(studentId, studentName);
            consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertNewStudents()
        {
            consoleView.DisplayMessage("Enter the new student name:");
            string studentName = consoleView.GetInput("Enter student name: ");
            int generatedId = storageManager.InsertStudent(studentName);
            consoleView.DisplayMessage($"Student inserted. Generated ID: {generatedId}");
        }
        private static void DeleteStudentsByName()
        {
            int rowsAffected;
            consoleView.DisplayMessage("Enter the name of the student to delete:");
            string studentName = consoleView.GetInput("Student name: ");
            try
            {
                rowsAffected = storageManager.DeleteStudentByName(studentName);
                if (rowsAffected > 0)
                {
                    consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    consoleView.DisplayMessage($"No student found with that name '{studentName}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    consoleView.DisplayMessage("Cannot delete student because it is referenced by existing products.");
                }
                else
                {
                    consoleView.DisplayMessage($"SQL Error occurred while deleting student: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                consoleView.DisplayMessage($"Database error occurred while deleting student: {ex.Message}");
            }
            catch (Exception ex)
            {
                consoleView.DisplayMessage($"Error occurred while deleting student: {ex.Message}");
                Console.ReadLine();
            }
        }
        private static void ViewAllTeachers()
        {
            List<Teachers> teachersList = storageManager.AllTeachers;
            consoleView.DisplayTeachers(teachersList);
        }
        private static void UpdateTeachers()
        {
            consoleView.DisplayMessage("Enter teacher id to update:");
            int teacherId = consoleView.GetIntInput();
            consoleView.DisplayMessage("Enter new teacher name:");
            string teacherName = consoleView.GetInput("Teacher Name: ");
            int rowsAffected = storageManager.UpdateTeacher(teacherId, teacherName);
            consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertTeachers()
        {
            consoleView.DisplayMessage("Enter the new teacher name:");
            string teacherName = consoleView.GetInput("Enter teacher name: ");
            int generatedId = storageManager.InsertTeacher(teacherName);
            consoleView.DisplayMessage($"Teacher inserted. Generated ID: {generatedId}");
        }
        private static void DeleteTeachers()
        {
            int rowsAffected;
            consoleView.DisplayMessage("Enter the name of the teacher to delete:");
            string teacherName = consoleView.GetInput("Teacher name: ");
            try
            {
                rowsAffected = storageManager.DeleteTeacherByName(teacherName);
                if (rowsAffected > 0)
                {
                    consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    consoleView.DisplayMessage($"No teacher found with that name '{teacherName}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    consoleView.DisplayMessage("Cannot delete teacher because it is referenced by existing products.");
                }
                else
                {
                    consoleView.DisplayMessage($"SQL Error occurred while deleting teacher: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                consoleView.DisplayMessage($"Database error occurred while deleting teacher: {ex.Message}");
            }
            catch (Exception ex)
            {
                consoleView.DisplayMessage($"Error occurred while deleting teacher: {ex.Message}");
                Console.ReadLine();
            }
        }
        private static void ViewAllSubjects()
        {
            List<Subjects> subjectsList = storageManager.AllSubjects;
            consoleView.DisplaySubjects(subjectsList);
        }
        private static void UpdateSubjects()
        {
            consoleView.DisplayMessage("Enter subject id to update:");
            int subjectId = consoleView.GetIntInput();
            consoleView.DisplayMessage("Enter new subject name:");
            string subjectName = consoleView.GetInput("Subject Name: ");
            int rowsAffected = storageManager.UpdateSubject(subjectId, subjectName);
            consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertSubjects()
        {
            consoleView.DisplayMessage("Enter the new subject name:");
            string subjectName = consoleView.GetInput("Enter subject name: ");
            int generatedId = storageManager.InsertSubject(subjectName);
            consoleView.DisplayMessage($"Subject inserted. Generated ID: {generatedId}");
        }
        private static void DeleteSubjects()
        {
            int rowsAffected;
            consoleView.DisplayMessage("Enter the name of the subject to delete:");
            string subjectName = consoleView.GetInput("Subject name: ");
            try
            {
                rowsAffected = storageManager.DeleteSubjectByName(subjectName);
                if (rowsAffected > 0)
                {
                    consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    consoleView.DisplayMessage($"No subject found with that name '{subjectName}'.");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    consoleView.DisplayMessage("Cannot delete subject because it is referenced by existing products.");
                }
                else
                {
                    consoleView.DisplayMessage($"SQL Error occurred while deleting subject: {ex.Message}");
                }
            }
            catch (DbException ex)
            {
                consoleView.DisplayMessage($"Database error occurred while deleting subject: {ex.Message}");
            }
            catch (Exception ex)
            {
                consoleView.DisplayMessage($"Error occurred while deleting subject: {ex.Message}");
                Console.ReadLine();
            }
        }
    }    

}
