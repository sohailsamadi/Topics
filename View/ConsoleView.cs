using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Topics.Model;

namespace Topics.View
{
    public class ConsoleView
    {
        public void DisplayMainMenu()  
        {
            Console.WriteLine("Welcome to the lessons management System!");
            Console.WriteLine("1 Open Topics");
            Console.WriteLine("2 Open Students");
            Console.WriteLine("3 Open Teachers");
            Console.WriteLine("4 Open Subjects");
            Console.WriteLine("5 Exit");
            Console.WriteLine("Select an option:");
        }
        public void DisplayStudentsMenu()
        {
            Console.WriteLine("Welcome to the Students Management System!");
            Console.WriteLine("1 View Students");
            Console.WriteLine("2 Update Students");
            Console.WriteLine("3 Delete Students");
            Console.WriteLine("4 Insert Students");
            Console.WriteLine("5 Back to Main Menu");
            Console.WriteLine("Select an option:");
        }
        public void DisplayStudents(List<Students> studentsList)
        {
            Console.WriteLine("Students List:");
            foreach (Students student in studentsList)
            {
                Console.WriteLine($"ID: {student.studentID}, First Name: {student.studentFirstName}," +
                    $" Last Name: {student.studentLastName}, Age: {student.studentAge}, Birth Date: {student.studentBirthDate.ToShortDateString()}," +
                    $" Gender: {student.studentGender}, Year Level: {student.studentYearLevel}," +
                    $" Contact Number: {student.studentContactNumber}, Email Address: {student.studentEmailAddress}");
            }
        }
        public void DisplayTopicsMenu()
        {
            Console.WriteLine("Welcome to the Topic Management System!");
            Console.WriteLine("1 View Topics");
            Console.WriteLine("2 Update Topics");
            Console.WriteLine("3 Delete Topics");
            Console.WriteLine("4 Insert Topics");
            Console.WriteLine("5 Back to Main Menu");
            Console.WriteLine("Select an option:");
        }
        public void DisplayTopics(List<Model.TopicForSubjects> topicslist)
        {
            foreach (Model.TopicForSubjects topic in topicslist)
            {
                Console.WriteLine($"ID: {topic.TopicID}, Level: {topic.Level}, Description: {topic.TopicDescription}," +
                    $" Subject: {topic.TopicSubject}, Pages: {topic.TopicPages}");
            }
        
        }
        public void DisplayTeachersMenu()
        {
            Console.WriteLine("Welcome to the Teachers Management System!");
            Console.WriteLine("1 View Teachers");
            Console.WriteLine("2 Update Teachers");
            Console.WriteLine("3 Delete Teachers");
            Console.WriteLine("4 Insert Teachers");
            Console.WriteLine("5 Back to Main Menu");
            Console.WriteLine("Select an option:");
        }
        public void DisplayTeachers(List<Teachers> teachersList)
        {
            Console.WriteLine("Teachers List:");
            foreach (Teachers teacher in teachersList)
            {
                Console.WriteLine($"ID: {teacher.TeacherID}, First Name: {teacher.TeacherFirstName}," +
                    $" Last Name: {teacher.TeacherLastName}, Birth Date: {teacher.TeacherBirthdate.ToShortDateString()}," +
                    $" Field: {teacher.TeacherField}, Contact Number: {teacher.TeacherContactNumber}," +
                    $" Email Address: {teacher.TeacherEmailAddress}");
            }
        }
        public void DisplaySubjectsMenu()
        {
            Console.WriteLine("Welcome to the Subjects Management System!");
            Console.WriteLine("1 View Subjects");
            Console.WriteLine("2 Update Subjects");
            Console.WriteLine("3 Delete Subjects");
            Console.WriteLine("4 Insert Subjects");
            Console.WriteLine("5 Assign Subject to Teacher");
            Console.WriteLine("6 Assign Subject to Student");
            Console.WriteLine("7 View Teachers Assigned to Subject");
            Console.WriteLine("8 View Students Assigned to Subject");
            Console.WriteLine("9 Back to Main Menu");
            Console.WriteLine("Select an option:");
        }
        public void DisplaySubjects(List<Subjects> subjectsList)
        {
            Console.WriteLine("Subjects List:");
            foreach (Subjects subject in subjectsList)
            {
                Console.WriteLine($"ID: {subject.SubjectID}, Name: {subject.SubjectName}," +
                    $" Description: {subject.SubjectDescription}, Level: {subject.SubjectLevel}");
            }
        }


        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        public string GetInput()
        { 
            
            return Console.ReadLine();
        }
        public long  GetLongInput()
        {
            return long.Parse(Console.ReadLine());
        }
        public int GetIntInput()
        {
            return int.Parse(Console.ReadLine());
        }

    }
}