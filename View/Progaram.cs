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
                        DeleteStudentsByName();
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
            int generatedId = storageManager.InsertTopic(topicName);
            myconsoleView.DisplayMessage($"Topic inserted. Generated ID: {generatedId}");
        }


        private static void DeleteTopicsByName()
        {
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the topic to delete:");
            string topicName = myconsoleView.GetInput("Topic name: ");

            try
            {
                rowsAffected = storageManager.DeleteTopicByName(topicName);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No topic found with that name '{topicName}'.");
                }

            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK violation
                {
                    myconsoleView.DisplayMessage("Cannot delete topic because it is referenced by existing products.");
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
            List<Students> studentsList = storageManager.AllStudents;
            myconsoleView.DisplayStudents(studentsList);
        }
        private static void UpdateStudentsByName()
        {
            myconsoleView.DisplayMessage("Enter student id to update:");
            int studentId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new student name:");
            string studentName = myconsoleView.GetInput("Student Name: ");
            int rowsAffected = storageManager.UpdateStudent(studentId, studentName);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertNewStudents()
        {
            myconsoleView.DisplayMessage("Enter the new student name:");
            string studentName = myconsoleView.GetInput("Enter student name: ");
            int generatedId = storageManager.InsertStudent(studentName);
            myconsoleView.DisplayMessage($"Student inserted. Generated ID: {generatedId}");
        }
        private static void DeleteStudentsByName()
        {
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the student to delete:");
            string studentName = myconsoleView.GetInput("Student name: ");
            try
            {
                rowsAffected = storageManager.DeleteStudentByName(studentName);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No student found with that name '{studentName}'.");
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
            List<Teachers> teachersList = storageManager.AllTeachers;
            myconsoleView.DisplayTeachers(teachersList);
        }
        private static void UpdateTeachers()
        {
            myconsoleView.DisplayMessage("Enter teacher id to update:");
            int teacherId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new teacher name:");
            string teacherName = myconsoleView.GetInput("Teacher Name: ");
            int rowsAffected = storageManager.UpdateTeacher(teacherId, teacherName);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertTeachers()
        {
            myconsoleView.DisplayMessage("Enter the new teacher name:");
            string teacherName = myconsoleView.GetInput("Enter teacher name: ");
            int generatedId = storageManager.InsertTeacher(teacherName);
            myconsoleView.DisplayMessage($"Teacher inserted. Generated ID: {generatedId}");
        }
        private static void DeleteTeachers()
        {
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the teacher to delete:");
            string teacherName = myconsoleView.GetInput("Teacher name: ");
            try
            {
                rowsAffected = storageManager.DeleteTeacherByName(teacherName);
                if (rowsAffected > 0)
                {
                    myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
                }
                else
                {
                    myconsoleView.DisplayMessage($"No teacher found with that name '{teacherName}'.");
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
            List<Subjects> subjectsList = storageManager.AllSubjects;
            myconsoleView.DisplaySubjects(subjectsList);
        }
        private static void UpdateSubjects()
        {
            myconsoleView.DisplayMessage("Enter subject id to update:");
            int subjectId = myconsoleView.GetIntInput();
            myconsoleView.DisplayMessage("Enter new subject name:");
            string subjectName = myconsoleView.GetInput("Subject Name: ");
            int rowsAffected = storageManager.UpdateSubject(subjectId, subjectName);
            myconsoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InsertSubjects()
        {
            myconsoleView.DisplayMessage("Enter the new subject name:");
            string subjectName = myconsoleView.GetInput("Enter subject name: ");
            int generatedId = storageManager.InsertSubject(subjectName);
            myconsoleView.DisplayMessage($"Subject inserted. Generated ID: {generatedId}");
        }
        private static void DeleteSubjects()
        {
            int rowsAffected;
            myconsoleView.DisplayMessage("Enter the name of the subject to delete:");
            string subjectName = myconsoleView.GetInput("Subject name: ");
            try
            {
                rowsAffected = storageManager.DeleteSubjectByName(subjectName);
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
