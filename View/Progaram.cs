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

namespace Topics.View
{
    public class Progaram
    {
        public static StorageManager storagemanager;
        public static ConsoleView consoleView;
        static void Main(string[] args)
        {
            string connectionString = "Data Source=DESKTOP-0F7J9G3;Initial Catalog=Topics;Integrated Security=True";
            storagemanager = new StorageManager(connectionString);
            consoleView = new ConsoleView();
            bool exit = false;
            while (!exit)
            {
                consoleView.DisplayTopicsMenu();
                string choice = consoleView.GetInput("Select an option: ");

                switch (choice)
                {
                    case "1":
                        ViewAllTopics();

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
            }

        }
        //    consoleView.DisplayStudentsMenu();
        //    string choice1 = consoleView.GetInput("Select an option: ");
        //    switch (choice1)
        //    {
        //        case "1":
        //            ViewAllStudents();
        //            break;
        //        case "2":
        //            UpdateStudents();
        //            break;
        //        case "3":
        //            InsertStudents();
        //            break;
        //        case "4":
        //            DeleteStudents();
        //            break;
        //        case "5":
        //            exit = true;
        //            break;
        //        default:
        //            consoleView.DisplayMessage("Invalid option. Please try again.");
        //            break;
        //    }
        //    consoleView.DisplayTeachersMenu();
        //     string choice2 = consoleView.GetInput("Select an option: ");
        //    switch (choice2)
        //    {
        //        case "1":
        //            ViewAllTeachers();
        //            break;
        //        case "2":
        //            UpdateTeachers();
        //            break;
        //        case "3":
        //            InsertTeachers();
        //            break;
        //        case "4":
        //            DeleteTeachers();
        //            break;
        //        case "5":
        //            exit = true;
        //            break;
        //        default:
        //            consoleView.DisplayMessage("Invalid option. Please try again.");
        //            break;
        //    }
        //    consoleView.DisplaysubjectsMenu();
        //    string choice3 = consoleView.GetInput("Select an option: ");
        //    switch (choice3)
        //    {
        //        case "1":
        //            ViewAllSubjects();
        //            break;
        //        case "2":
        //            UpdateSubjects();
        //            break;
        //        case "3":
        //            InsertSubjects();
        //            break;
        //        case "4":
        //            DeleteSubjects();
        //            break;
        //        case "5":
        //            exit = true;
        //            break;
        //        default:
        //            consoleView.DisplayMessage("Invalid option. Please try again.");
        //            break;
        //    }
        //    storagemanager.CloseConnection();
        //}

        private static void ViewAllTopics()
        {
            List<TopicsForSubjects> topicsList = storagemanager.AllTopics;
            consoleView.DisplayTopics(topicsList);
        }

        private static void UpdateTopicsName()
        {
            consoleView.DisplayMessage("enter topic id to update:");
            int topicId = consoleView.GetIntInput();
            consoleView.DisplayMessage("Enter new topic name:");
            string TopicName = consoleView.GetInput("Topic Name: ");
            int rowsAffected = storagemanager.UpdateTopic(topicId, TopicName);
            consoleView.DisplayMessage($"Rows affected: {rowsAffected}");
        }
        private static void InserNewTopics()
        {
            consoleView.DisplayMessage("Enter the new topic name:");
            string topicName = consoleView.GetInput("Enter topic name: ");
            int generatedId = storagemanager.InsertTopic(topicName);
            consoleView.DisplayMessage($"Topic inserted. Generated ID: {generatedId}");
        }


        private static void DeleteTopicsByName()
        {
            int rowsAffected;
            consoleView.DisplayMessage("Enter the name of the topic to delete:");
            string topicName = consoleView.GetInput("Topic name: ");

            try
            {
                rowsAffected = storagemanager.DeleteTopicByName(topicName);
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
    }
}
