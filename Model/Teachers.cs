using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Teachers
    {
        public int TeacherId { get; set; }
        public string TeacherFirstName { get; set; }
        public string TeacherLastName { get; set; }
        public DateTime TeacherBirthdate { get; set; }
        public string TeacherField { get; set; }
        public int TeacherContactNumber { get; set; }
        public string TeacherEmailAddress { get; set; }

        public Teachers(int teacherId, string teacherFirstName, string teacherLastName,
            DateTime teacherBirthdate, string teacherField, int teacherContactNumber,
            string teacherEmailAddress)
        {
            TeacherId = teacherId;
            TeacherFirstName = teacherFirstName;
            TeacherLastName = teacherLastName;
            TeacherBirthdate = teacherBirthdate;
            TeacherField = teacherField;
            TeacherContactNumber = teacherContactNumber;
            TeacherEmailAddress = teacherEmailAddress;
        }

        public Teachers()
        {
        }
    }
    
}
