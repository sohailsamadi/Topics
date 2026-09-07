namespace Topics.View
{
    public class TopicsForSubjects
    {
        public string topicName;
        public  string topicLevel;
        public  string topicDescription;
        public string topicSubject;
        public int topicPages;
        public TopicsForSubjects(string topicName,string topicLevel, 
            string topicDescription, string topicSubject, int topicPages)
        {
            this.topicName = topicName;
            this.topicLevel = topicLevel;
            this.topicDescription = topicDescription;
            this.topicSubject = topicSubject;
            this.topicPages = topicPages;
        }
    }

}