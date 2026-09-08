using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Subjects
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectDescription { get; set; }
        public int SubjectYearLevel { get; set; }
        public Subjects(int subjectId, string subjectName,
            string subjectDescription, int subjectYearLevel)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
            SubjectDescription = subjectDescription;
            SubjectYearLevel = subjectYearLevel;
        }

        public Subjects()
        {
        }
    }

}
