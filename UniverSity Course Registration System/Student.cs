using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
	// =========================
	// Student Class
	// =========================
	public class Student
	{
		public string StudentId { get; private set; }
		public string Name { get; private set; }
		public string Major { get; private set; }
		public int MaxCredits { get; private set; }

		public List<string> CompletedCourses { get; private set; }
		public List<Course> RegisteredCourses { get; private set; }

		public Student(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
		{
			StudentId = id;
			Name = name;
			Major = major;
			MaxCredits = maxCredits;
			CompletedCourses = completedCourses ?? new List<string>();
			RegisteredCourses = new List<Course>();
		}

		public int GetTotalCredits()
		{
			// TODO: Return sum of credits of all RegisteredCourses
			if (RegisteredCourses == null)
			{
				throw new NotImplementedException("NO registered courses are present to calculate credits.");
			}


			return RegisteredCourses.Sum(x => x.Credits);

		}

		public bool CanAddCourse(Course course)
		{
			// TODO:
			// 1. Course should not already be registered
			// 2. Total credits + course credits <= MaxCredits
			// 3. Course prerequisites must be satisfied

			if (course.Credits > 4 || course.Credits < 1) throw new NotImplementedException("Credit for single course should be strictly between 1-4");
			if ((course.Credits + GetTotalCredits()) > MaxCredits) throw new NotImplementedException("Reduce credits of the course, as total credits are exceeding max limit.");
			foreach (Course registered_course in RegisteredCourses)
			{
				if (registered_course.CourseCode == course.CourseCode) throw new NotImplementedException("Course cannot be added, as course code already exists");

			}

			return true;
		}

		public bool AddCourse(Course course)
		{
			// TODO:
			// 1. Call CanAddCourse
			// 2. Check course capacity
			// 3. Add course to RegisteredCourses
			// 4. Call course.EnrollStudent()

			if (CanAddCourse(course) && !course.IsFull())
			{
				RegisteredCourses.Add(course);
				course.EnrollStudent();
				return true;
			}

			return false;

		}

		public bool DropCourse(string courseCode)
		{
			// TODO:
			// 1. Find course by code
			// 2. Remove from RegisteredCourses
			// 3. Call course.DropStudent()

			Course remove_course = RegisteredCourses.First(x => x.CourseCode == courseCode);

			if (remove_course == null)
			{
				throw new NotImplementedException($"There is no course with the code {courseCode} to drop.");
			}

			if (RegisteredCourses.Remove(remove_course)) return true;

			return false;

		}

		public void DisplaySchedule()

		{
			// TODO:
			// Display course code, name, and credits
			// If no courses registered, display appropriate message

			foreach (Course course in RegisteredCourses)
			{
				Console.WriteLine($"Code: {course.CourseCode}, Name: {course.CourseName}, Credits: {course.Credits}");
			}

		}
	}
}
