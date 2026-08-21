//using Lab_Assignment3;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lab_Assignment3
//{

//    class Student
//    {
//        public int Rollnumber { get; set; }
//        public string Name { get; set; }
//        public string Course { get; set; }
//        public int Semester { get; set; }

//        public Student(int rollnumber, string name , string course, int semester)
//        {
//            Rollnumber = rollnumber;
//            Name = name;
//            Course = course;
//            Semester = semester;
//        }
//        public override bool Equals(object obj)
//        {
//            Student other = obj as Student;
//            if(other == null)
//            {
//                return false;
//            }
//            return Rollnumber == other.Rollnumber &&
//                Name == other.Name &&
//                Course == other.Course &&
//                Semester == other.Semester;
//        }
//        public override int GetHashCode()
//        {
//            return Rollnumber.GetHashCode() ^
//               Name.GetHashCode() ^
//               Course.GetHashCode() ^
//               Semester.GetHashCode();
//        }

//    }
//}
//class Program6
//{
//    static void run( string[] args)
//    {
//        Student s1 = new Student(101, "Devesh", "MCA", 3);
//        Student s2 = new Student(102, "Rahul", "BCA", 2);
//        Console.WriteLine("Student 1: " + s1.Name);
//        Console.WriteLine("Student 2: " + s2.Name);

//        Console.WriteLine("Are students equal? " + s1.Equals(s2));
    

//    }
//}
