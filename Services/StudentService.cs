using CampusLink.Models;
using CampusLink.Services;

namespace CampusLink.Services
{
    public class StudentService : IStudentService
    {
        private static List<Student> _students = new List<Student>();
        private static int _studentCounter = 1;

        public StudentService()
        {
            // Add some sample students for demo
            if (_students.Count == 0)
            {
                _students.Add(new Student {
                    StudentID = "STU0001",
                    Name = "John Smith",
                    Gender = "Male",
                    Age = 20,
                    Email = "john.smith@student.ndejje.ac.ug",
                    Phone = "+256-712-345-678",
                    Course = "Computer Science",
                    RegistrationDate = DateTime.Now.AddDays(-30)
                });

                _students.Add(new Student {
                    StudentID = "STU0002", 
                    Name = "Mary Johnson",
                    Gender = "Female",
                    Age = 22,
                    Email = "mary.johnson@student.ndejje.ac.ug",
                    Phone = "+256-712-345-679",
                    Course = "Information Technology",
                    RegistrationDate = DateTime.Now.AddDays(-15)
                });
            }
        }

        public List<Student> GetAllStudents()
        {
            return _students.OrderBy(s => s.Name).ToList();
        }

        public Student GetStudentById(string studentId)
        {
            return _students.FirstOrDefault(s => s.StudentID == studentId);
        }

        public void AddStudent(Student student)
        {
            student.StudentID = $"STU{_studentCounter:0000}";
            student.RegistrationDate = DateTime.Now;
            _students.Add(student);
            _studentCounter++;
        }

        public void UpdateStudent(Student updatedStudent)
        {
            var existingStudent = _students.FirstOrDefault(s => s.StudentID == updatedStudent.StudentID);
            if (existingStudent != null)
            {
                existingStudent.Name = updatedStudent.Name;
                existingStudent.Gender = updatedStudent.Gender;
                existingStudent.Age = updatedStudent.Age;
                existingStudent.Email = updatedStudent.Email;
                existingStudent.Phone = updatedStudent.Phone;
                existingStudent.Course = updatedStudent.Course;
            }
        }

        public void DeleteStudent(string studentId)
        {
            var student = _students.FirstOrDefault(s => s.StudentID == studentId);
            if (student != null)
            {
                _students.Remove(student);
            }
        }

        public int GetStudentCount()
        {
            return _students.Count;
        }
    }
}