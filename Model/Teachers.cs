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
        public long TeacherBirthdate { get; set; }
        public int TeacherField { get; set; }
        public int TeacherContactNumber { get; set; }
        public string TeacherEmailAddress { get; set; }

        public Teachers(int TeacherId, string TeacherFirstName, string TeacherLastName,
            string TeacherBirthdate, int TeacherField, int TeacherContactNumber,
            string TeacherEmailAddress)
        {
            TeacherId = TeacherId;
            TeacherFirstName = TeacherFirstName;
            TeacherLastName = TeacherLastName;
            TeacherBirthdate = TeacherBirthdate;
            TeacherField = TeacherField;
            TeacherContactNumber = TeacherContactNumber;
            TeacherEmailAddress = TeacherEmailAddress;
        }

    }
    
}
