using System;
using System.Collections.Generic;

namespace ELearningPlatform
{
    public class Course
    {
        public string CourseId { get; private set; }
        public string CourseTitle { get; private set; }
        public int DurationHours { get; private set; }
        public double CourseFee { get; private set; }

        public Course(string courseId, string courseTitle, int durationHours, double courseFee)
        {
            CourseId = courseId;
            CourseTitle = courseTitle;
            DurationHours = durationHours;
            CourseFee = courseFee;
        }

        public virtual void DisplayCourseDetails()
        {
            Console.WriteLine("Course ID     : " + CourseId);
            Console.WriteLine("Course Title  : " + CourseTitle);
            Console.WriteLine("Duration      : " + DurationHours + " hrs");
            Console.WriteLine("Course Fee    : ₹" + CourseFee);
        }
    }

    public class ProgrammingCourse : Course
    {
        public string ProgrammingLanguage { get; private set; }

        public ProgrammingCourse(string courseId, string courseTitle, int durationHours,
                                 double courseFee, string programmingLanguage)
            : base(courseId, courseTitle, durationHours, courseFee)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Language Used : " + ProgrammingLanguage);
        }
    }

    public class LanguageCourse : Course
    {
        public string LanguageName { get; private set; }

        public LanguageCourse(string courseId, string courseTitle, int durationHours,
                              double courseFee, string languageName)
            : base(courseId, courseTitle, durationHours, courseFee)
        {
            LanguageName = languageName;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Language      : " + LanguageName);
        }
    }

    public class DesignCourse : Course
    {
        public string DesignTool { get; private set; }

        public DesignCourse(string courseId, string courseTitle, int durationHours,
                            double courseFee, string designTool)
            : base(courseId, courseTitle, durationHours, courseFee)
        {
            DesignTool = designTool;
        }

        public override void DisplayCourseDetails()
        {
            base.DisplayCourseDetails();
            Console.WriteLine("Design Tool   : " + DesignTool);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Course> courses = new List<Course>()
            {
                new ProgrammingCourse("PRG101", "Full Stack Development", 120, 15000, "JavaScript"),
                new ProgrammingCourse("PRG102", "Data Structures with C#", 80, 9000, "C#"),
                new LanguageCourse("LNG101", "Spoken French - Beginner", 60, 6000, "French"),
                new LanguageCourse("LNG102", "Business English", 40, 4500, "English"),
                new DesignCourse("DSN101", "UI/UX Fundamentals", 50, 7000, "Figma"),
                new DesignCourse("DSN102", "Graphic Design Basics", 45, 5500, "Adobe Photoshop")
            };

            Console.WriteLine("=========================================");
            Console.WriteLine("E-LEARNING PLATFORM CATALOG");
            Console.WriteLine("=========================================");

            foreach (Course course in courses)
            {
                Console.WriteLine("\n------------------------------");
                course.DisplayCourseDetails();
            }

            Console.WriteLine("\n=========================================");
            Console.WriteLine("Total Courses Offered: " + courses.Count);
            Console.WriteLine("=========================================");
        }
    }
}