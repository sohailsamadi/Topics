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
        public void DisplayTopicsList(List<Topics> topicsList)
        {
            Console.WriteLine("Topics List:");
            foreach (Topics topicobject in topicsList)
            {
                Console.WriteLine($"Name: {topicobject.topicName}, Level:" +
                    $" {topicobject.topicLevel}, Description: {topicobject.topicDescription}," +
                    $" Subject: {topicobject.topicSubject}, Pages: {topicobject.topicPages}");
            }
        }
    }
}
