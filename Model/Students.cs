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
        public int studentId { get; set; }
        public string studentFirstname { get; set; }
        public string studentLastName { get; set; }
        public int studentAge { get; set; }
        public DateTime studentBirthDate { get; set; }
        public string studentGender { get; set; }
        public int studentYearLevel { get; set; }
        public long studentContactNumber { get; set; }
        public string studentEmailAddress { get; set; }
        public int studentNationalID { get; set; }


        public Students(int studentId, string studentFirstname, string studentLastName,
            int studentAge, DateTime studentBirthDate, string studentGender, int studentYearLevel,
            long studentContactNumber, string studentEmailAddress, int studentNationalID)
        {
            this.studentId = studentId;
            this.studentFirstname = studentFirstname;
            this.studentLastName = studentLastName;
            this.studentAge = studentAge;
            this.studentBirthDate = studentBirthDate;
            this.studentGender = studentGender;
            this.studentYearLevel = studentYearLevel;    
            this.studentContactNumber = studentContactNumber;
            this.studentEmailAddress = studentEmailAddress;
            this.studentNationalID = studentNationalID;
        }   

        public Students()
        {
        }
    }

}
