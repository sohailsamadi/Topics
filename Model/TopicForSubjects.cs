using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class TopicForSubjects
    {
        public int TopicLevel { get; set; }
        public string TopicDescription { get; set; }
        public string TopicSubject { get; set; }
        public int TopicPages { get; set; }
        public TopicForSubjects( int topicLevel, string topicDescription,
            string topicSubject, int topicPages)
        {
       
            TopicLevel = topicLevel;
            TopicDescription = topicDescription;
            TopicSubject = topicSubject;
            TopicPages  = topicPages;
        }

        public TopicForSubjects()
        {
        }
    }
}
