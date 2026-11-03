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
        public String SubjectYearLevel { get; set; }
        public Subjects(int subjectID, string subjectName,
            string subjectDescription, String subjectYearLevel)
        {
            SubjectID = subjectID;
            SubjectName = subjectName;
            SubjectDescription = subjectDescription;
            SubjectYearLevel = subjectYearLevel;
        }

        public Subjects()
        {
        }
    }

}
