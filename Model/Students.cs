using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Students
    {
        public int studentId { get; set; }
        public string studentFirstname { get; set; }
        public string studentLastName { get; set; }
        public DateTime studentBirthDate { get; set; }
        public string studentGender { get; set; }
        public int studentYearLevel { get; set; }
        public int studentAge { get; set; } 
        public long studentContactNumber { get; set; }
        public string studentEmailAddress { get; set; }
        public int studentACNumber { get; set; }
        public string studentAddress { get; set; }


        public Students(int studentId, string studentFirstname, string studentLastName,
            DateTime studentBirthDate, string studentGender, int studentYearLevel,
            int studentAge, long studentContactNumber, string studentEmailAddress,
            int studentACNumber, string studentAddress)
        {
            this.studentId = studentId;
            this.studentFirstname = studentFirstname;
            this.studentLastName = studentLastName;
            this.studentBirthDate = studentBirthDate;
            this.studentGender = studentGender;
            this.studentYearLevel = studentYearLevel;
            this.studentAge = studentAge;
            this.studentContactNumber = studentContactNumber;
            this.studentEmailAddress = studentEmailAddress;
            this.studentACNumber = studentACNumber;
            this.studentAddress = studentAddress;
        }

        public Students()
        {
        }
    }

}
