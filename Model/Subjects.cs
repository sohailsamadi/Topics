using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Subjects
    {
        public int SubjectID { get; set; }
        public string SubjectName { get; set; }
        public string SubjectDescription { get; set; }
        public String SubjectLevel { get; set; }
        public Subjects(int subjectID, string subjectName,
            string subjectDescription, String subjectLevel)
        {
            SubjectID = subjectID;
            SubjectName = subjectName;
            SubjectDescription = subjectDescription;
            SubjectLevel = subjectLevel;
        }

        public Subjects()
        {
        }
    }

}
