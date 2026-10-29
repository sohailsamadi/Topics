using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topics.Model
{
    public class Students
    {
        public int studentID { get; set; }
        public string studentFirstName { get; set; }
        public string studentLastName { get; set; }
        public int studentAge { get; set; }
        public DateTime studentBirthDate { get; set; }
        public string studentGender { get; set; }
        public int studentYearLevel { get; set; }
        public string studentContactNumber { get; set; }
        public string studentEmailAddress { get; set; }


        public Students(int studentID, string studentFirstname, string studentLastName,
            int studentAge, DateTime studentBirthDate, string studentGender, int studentYearLevel,
            string studentContactNumber, string studentEmailAddress)
        {
            this.studentID = studentID;
            this.studentFirstName = studentFirstname;
            this.studentLastName = studentLastName;
            this.studentAge = studentAge;
            this.studentBirthDate = studentBirthDate;
            this.studentGender = studentGender;
            this.studentYearLevel = studentYearLevel;    
            this.studentContactNumber = studentContactNumber;
            this.studentEmailAddress = studentEmailAddress;
        }   

        public Students()
        {
        }
    }

}
