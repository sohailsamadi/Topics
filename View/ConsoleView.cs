using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.View
{
    public class ConsoleView
    {
        public void DisplayTopicsMenu()
        {
            Console.WriteLine("Welcome to the Topics Management System!");
            Console.WriteLine("1 View Topics");
            Console.WriteLine("2 Update Topics");
            Console.WriteLine("3 Delete Topics");
            Console.WriteLine("4 Insert Topics");
            Console.WriteLine("5 Exit");
            Console.WriteLine("Select an option:");
        }
        public void DisplayTopics(List<TopicsForSubjects> topicsList)
        {
            Console.WriteLine("Topics List:");
            foreach (TopicsForSubjects topicobject in topicsList)
            {
                Console.WriteLine($"Name: {topicobject.topicName}, Level:" +
                    $" {topicobject.topicLevel}, Description: {topicobject.topicDescription}," +
                    $" Subject: {topicobject.topicSubject}, Pages: {topicobject.topicPages}");
            }
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
        public string GetInput(string prompt)
        {
            return Console.ReadLine();
        }
        public int GetIntInput()
        {
            return int.Parse(Console.ReadLine());
        }

        internal static void DisplayStudentsMenu()
        {
            throw new NotImplementedException();
        }
    }
}