using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class TopicForSubjects
    {
        public int TopicID { get; set; }
        public int Level { get; set; }
        public string TopicDescription { get; set; }
        public int TopicSubject { get; set; }
        public int TopicPages { get; set; }
        public TopicForSubjects(int topicID, int topicLevel, string topicDescription,
            int topicSubject, int topicPages)
        {
            TopicID = topicID;
            Level = topicLevel;
            TopicDescription = topicDescription;
            TopicSubject = topicSubject;
            TopicPages  = topicPages;
        }

        public TopicForSubjects()
        {
        }
    }
}
