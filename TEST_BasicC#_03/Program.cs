using System;
using System.Security.Cryptography.X509Certificates;

namespace ExampleDaTaType
{
    // lihk'8]kl Student เพื่อแสดงตัวอย่างชนิดข้อมูล
    public class Student
    {
        // ชนิดข้อมูลพื้นฐาน
        public int Id;         // จำนวนเต็ม
        public string Name;    // ข้อความ
        public double GPA;     // ทศนิยม 2 เท่า
        public bool IsPassed;  // ค่าจริง/เท็จ
        public char Grade;     //ตัวอักษรเดียว

        public DateTime BirthDate;  //วันที่และเวลา
        public string[] Subjects;   // อาเรย์ของ string

        public Student(int id, string name, double gpa, bool isPassed, char grade, DateTime birthDate, string[] subjects)
        {
            Id = id;
            Name = name;
            GPA = gpa;
            IsPassed = isPassed;
            Grade = grade;
            BirthDate = birthDate;
            Subjects = subjects;
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Student Information:");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"name: {Name}");
            Console.WriteLine($"GPA: {GPA}");
            Console.WriteLine($"Passed: {IsPassed}");
            Console.WriteLine($"Grade: {Grade}");
            Console.WriteLine($"Birth Date: {BirthDate}");
            Console.WriteLine("Subjects:");
            foreach (var subject in Subjects)
            {
                Console.WriteLine($"-{subject}");
            }


        }


    }

    class Program
    {
        static void Main(string[] args)
        {
            Student stul = new Student(
                101,
                "koko",
                3.75,
                true,
                'A',
                new DateTime(2003, 5, 10),
                new string[] { "Programming", "Mathemtics", "Databass" }
            );

            stul.DisplayInfo();

            Console.ReadLine();
        }

    }
}

