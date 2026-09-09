using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topics.Model;

namespace Topics.View
{
    public class ConsoleView
    {
        public void DisplayTopicsMenu()
        {
            Console.WriteLine("Welcome to the Topics Management System!");
            Console.WriteLine("1 View Topics");
            Console.WriteLine("2 Update Topics");
            Console.WriteLine("3 Delete Topics");
            Console.WriteLine("4 Insert Topics");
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
            Console.WriteLine("5 Exit");
            Console.WriteLine("Select an option:");
        }
        public void DisplayTeachersMenu()
        {
            Console.WriteLine("Welcome to the Teachers Management System!");
            Console.WriteLine("1 View Teachers");
            Console.WriteLine("2 Update Teachers");
            Console.WriteLine("3 Delete Teachers");
            Console.WriteLine("4 Insert Teachers");
            Console.WriteLine("5 Exit");
            Console.WriteLine("Select an option:");
        }
        public void DisplaySubjectsMenu()
        {
            Console.WriteLine("Welcome to the Subjects Management System!");
            Console.WriteLine("1 View Subjects");
            Console.WriteLine("2 Update Subjects");
            Console.WriteLine("3 Delete Subjects");
            Console.WriteLine("4 Insert Subjects");
            Console.WriteLine("5 Exit");
            Console.WriteLine("Select an option:");
        }
        public void DisplayTopics(List<TopicsForSubjects> topicsList)
        {
            Console.WriteLine("Topics List:");
            foreach (TopicsForSubjects topicobject in topicsList)
            {
                Console.WriteLine($"Name: {topicobject.topicName}, Level:" +
                    $" {topicobject.topicLevel}, Description: {topicobject.topicDescription}," +
                    $" Subject: {topicobject.topicSubject}, Pages: {topicobject.topicPages}");
            }
        
        }
        public void DisplayStudents(List<Students> studentsList)
        {
            Console.WriteLine("Students List:");
            foreach (Students student in studentsList)
            {
                Console.WriteLine($"ID: {student.studentId}, First Name: {student.studentFirstname}," +
                    $" Last Name: {student.studentLastName}, Age: {student.studentAge}," +
                    $" Birth Date: {student.studentBirthDate.ToShortDateString()}, Gender: {student.studentGender}," +
                    $" Year Level: {student.studentYearLevel}");
            }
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
        public void DisplaySubjects(List<Subjects> subjectsList)
        {
            Console.WriteLine("Subjects List:");
            foreach (Subjects subject in subjectsList)
            {
                Console.WriteLine($"ID: {subject.SubjectId}, Name: {subject.SubjectName}," +
                    $" Description: {subject.SubjectDescription}, Year Level: {subject.SubjectYearLevel}");
            }
        }
        public  void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
        public string GetInput(string prompt)
        {
            return Console.ReadLine();
        }
        public int GetIntInput()
        {
            return int.Parse(Console.ReadLine());
        }

    }

}