using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
	// =========================
	// University System Class
	// =========================
	public class UniversitySystem
	{
		public Dictionary<string, Course> AvailableCourses { get; private set; }
		public Dictionary<string, Student> Students { get; private set; }

		public UniversitySystem()
		{
			AvailableCourses = new Dictionary<string, Course>();
			Students = new Dictionary<string, Student>();
		}

		public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
		{
			// TODO:
			// 1. Throw ArgumentException if course code exists
			// 2. Create Course object
			// 3. Add to AvailableCourses
			if (AvailableCourses.ContainsKey(code))
			{
				throw new ArgumentException("Course code already exists");
			}

			//Course.Course course = new Course() { CourseCode = code, CourseName = name, Credits = credits, MaxCapacity = maxCapacity, Prerequisites = prerequisites };
			AvailableCourses.Add(code, new Course(code, name, credits, maxCapacity, prerequisites));
		}

		public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
		{
			// TODO:
			// 1. Throw ArgumentException if student ID exists
			// 2. Create Student object
			// 3. Add to Students dictionary
			if (Students.ContainsKey(id))
			{
				throw new ArgumentException("Student id already exists");
			}

			Student student = new Student(id, name, major, maxCredits, completedCourses);
			Students.Add(id, student);
		}

		public bool RegisterStudentForCourse(string studentId, string courseCode)
		{
			// TODO:
			// 1. Validate student and course existence
			// 2. Call student.AddCourse(course)
			// 3. Display meaningful messages


			Course course = AvailableCourses.FirstOrDefault(x => x.Key == courseCode).Value;
			Student student = Students.FirstOrDefault(x => x.Key == studentId).Value;

			student.AddCourse(course);
			return true;
		}

		public bool DropStudentFromCourse(string studentId, string courseCode)
		{
			// TODO:
			// 1. Validate student existence
			// 2. Call student.DropCourse(courseCode)

			if (!Students.ContainsKey(studentId))
			{
				throw new NotImplementedException($"There is no student with the id {studentId}");
			}

			Student student = Students.FirstOrDefault(x => x.Key == studentId).Value;
			student.DropCourse(courseCode);
			return true;

		}

		public void DisplayAllCourses()
		{
			// TODO:
			// Display course code, name, credits, enrollment info
			foreach (var course in AvailableCourses)
			{
				Console.WriteLine($"Code: {course.Value.CourseCode}, Name: {course.Value.CourseName}, Credits: {course.Value.Credits}");

			}

		}

		public void DisplayStudentSchedule(string studentId)
		{
			// TODO:
			// Validate student existence
			// Call student.DisplaySchedule()

			if (!Students.ContainsKey(studentId))
			{
				throw new NotImplementedException($"There is no student with the id {studentId}");
			}

			Student res = Students.FirstOrDefault(x => x.Value.StudentId == studentId).Value;

			res.DisplaySchedule();

		}

		public void DisplaySystemSummary()
		{
			// TODO:
			// Display total students, total courses, average enrollment
			int total_students = Students.Count;
			int total_courses = AvailableCourses.Count;
			int average_enrollment = total_students / total_courses;


		}
	}
}
