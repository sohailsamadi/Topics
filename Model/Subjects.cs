using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Subjects
    {
        public int subjectId { get; set; }
        public string subjectName { get; set; }
        public string subjectDescription { get; set; }
        public int subjectYearLevel { get; set; }
        public int subjectSemester { get; set; }
        public Subjects(int subjectId, string subjectName,
            string subjectDescription, int subjectYearLevel,
            int subjectSemester)
        {
            subjectId = subjectId;
            subjectName = subjectName;
            subjectDescription = subjectDescription;
            subjectYearLevel = subjectYearLevel;
            subjectSemester = subjectSemester;
        }
    }

}
