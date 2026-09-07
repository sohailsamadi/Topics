using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class TopicForSubjects
    {
        public string topicName { get; set; }
        public int topicLevel { get; set; }
        public string topicDescription { get; set; }
        public string topicSubject { get; set; }
        public int topicPages { get; set; }
        public TopicForSubjects(string topicName, int topicLevel, string topicDescription,
            string topicSubject, int topicPages)
        {
            topicName = topicName;
            topicLevel = topicLevel;
            topicDescription = topicDescription;
            topicSubject = topicSubject;
            topicPages = topicPages;
        }

        public TopicForSubjects()
        {

        }


    }
}
