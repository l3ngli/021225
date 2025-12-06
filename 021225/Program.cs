using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _021225
{
    internal class Program
    {
        class StudentPersonalInfo
        {
            public string FirstName { get; set; }
            public string Surname { get; set; }
            public string Lastname { get; set; }
            public string ZnakZodiaka { get; set; }
        }

        class StudentAddress
        {
            public string Country { get; set; }
            public string Region { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public int HouseNumber { get; set; }
            public char? Korpus { get; set; }
            public short PostalCode { get; set; }
        }

        class StudentBirthInfo
        {
            public int BirthDay { get; set; }
            public int BirthMonth { get; set; }
            public int BirthYear { get; set; }
        }

        class StudentEnrollmentInfo
        {
            public int StartDay { get; set; }
            public int StartMonth { get; set; }
            public int StartYear { get; set; }
            public int Kurs { get; set; }
            public string GroupName { get; set; }
            public string Specialization { get; set; }
            public string TeacherName { get; set; }
            public string SubjectName { get; set; }
        }

        class StudentAttendance
        {
            public int StudentsCount { get; set; }
            public int LessonsVisited { get; set; }
            public int LessonsLate { get; set; }
        }

        class StudentGrades
        {
            public int[] DzRates { get; set; }
            public float DzAverageRate { get; set; }
            public int[] PracticeRates { get; set; }
            public float PracticeAverageRate { get; set; }
            public int[] ExamRates { get; set; }
            public float ExamAverageRate { get; set; }
            public int[] ZachetRates { get; set; }
            public int ZachetCount { get; set; }
            public float ZachetAverageRate { get; set; }
            public double TotalAverageRate { get; set; }
        }
        class Student
        {
            public StudentPersonalInfo PersonalInfo { get; set; }
            public StudentAddress Address { get; set; }
            public StudentBirthInfo BirthInfo { get; set; }
            public StudentEnrollmentInfo Enrollment { get; set; }
            public StudentAttendance Attendance { get; set; }
            public StudentGrades Grades { get; set; }

            public Student()
            {
                PersonalInfo = new StudentPersonalInfo();
                Address = new StudentAddress();
                BirthInfo = new StudentBirthInfo();
                Enrollment = new StudentEnrollmentInfo();
                Attendance = new StudentAttendance();
                Grades = new StudentGrades();
            }
        }


        static void Main(string[] args)
        {
            Student student = new Student();

            student.PersonalInfo.FirstName = "Alisa";
            student.PersonalInfo.Surname = "Neliub";
            student.PersonalInfo.Lastname = "Olegivna";
            student.PersonalInfo.ZnakZodiaka = "Capricorn";

            student.Address.Country = "Ukraine";
            student.Address.Region = "Odesa";
            student.Address.City = "Odesa";
            student.Address.Street = "Deribasivska";
            student.Address.HouseNumber = 3;
            student.Address.Korpus = 'A';
            //student.Address.PostalCode = 65000;

            student.BirthInfo.BirthDay = 6;
            student.BirthInfo.BirthMonth = 1;
            student.BirthInfo.BirthYear = 2007;

            student.Enrollment.StartDay = 1;
            student.Enrollment.StartMonth = 9;
            student.Enrollment.StartYear = 2025;
            student.Enrollment.Kurs = 2;
            student.Enrollment.GroupName = "P45";
            student.Enrollment.Specialization = "Software development";
            student.Enrollment.TeacherName = "Zagoruyko";
            student.Enrollment.SubjectName = "C#";

            student.Attendance.StudentsCount = 20;
            student.Attendance.LessonsVisited = 40;
            student.Attendance.LessonsLate = 8;

            student.Grades.DzRates = new int[] { 10, 11, 12 };
            student.Grades.DzAverageRate = 11;
            student.Grades.PracticeRates = new int[] { 9, 10, 12 };
            student.Grades.PracticeAverageRate = 10.3f;
            student.Grades.ExamRates = new int[] { 12, 11 };
            student.Grades.ExamAverageRate = 11.5f;
            student.Grades.ZachetRates = new int[] { 12, 12, 11 };
            student.Grades.ZachetCount = 3;
            student.Grades.ZachetAverageRate = 11.6f;
            student.Grades.TotalAverageRate = 11.2;

            Console.WriteLine($"{student.PersonalInfo.FirstName} {student.PersonalInfo.Surname} {student.PersonalInfo.Lastname}");
            Console.WriteLine($"{student.Address.Country}, {student.Address.Region}, {student.Address.City}, {student.Address.PostalCode}");
            Console.WriteLine($"{student.Address.Street} {student.Address.HouseNumber}, {student.Address.Korpus}");
            Console.WriteLine($"{student.BirthInfo.BirthDay}.{student.BirthInfo.BirthMonth}.{student.BirthInfo.BirthYear}");
            Console.WriteLine($"Start: {student.Enrollment.StartDay}.{student.Enrollment.StartMonth}.{student.Enrollment.StartYear}");
            Console.WriteLine($"Kurs: {student.Enrollment.Kurs}, Group: {student.Enrollment.GroupName}");
            Console.WriteLine($"Specialization: {student.Enrollment.Specialization}");
            Console.WriteLine($"Teacher: {student.Enrollment.TeacherName}, Subject: {student.Enrollment.SubjectName}");
            Console.WriteLine($"StudentsCount: {student.Attendance.StudentsCount}");
            Console.WriteLine($"LessonsVisited: {student.Attendance.LessonsVisited}");
            Console.WriteLine($"LessonsLate: {student.Attendance.LessonsLate}");
            Console.WriteLine($"Dz Avg: {student.Grades.DzAverageRate}");
            Console.WriteLine($"Practice Avg: {student.Grades.PracticeAverageRate}");
            Console.WriteLine($"Exam Avg: {student.Grades.ExamAverageRate}");
            Console.WriteLine($"Zachet Avg: {student.Grades.ZachetAverageRate}");
            Console.WriteLine($"Total Avg: {student.Grades.TotalAverageRate}");
        }
    }
}
