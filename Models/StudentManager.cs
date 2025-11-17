using CampusLink.Models;
using CampusLink.Services;

namespace CampusLink.Services
{
    public class StudentManager : IManageStudents<Student>
    {
        private static List<Student> _students = new List<Student>();
        private static int _studentCounter = 1;

        public void Add(Student student)
        {
            // Generate unique student ID
            student.StudentID = $"STU{_studentCounter:0000}";
            _studentCounter++;
            _students.Add(student);
        }

        public void Edit(Student updatedStudent)
        {
            var existingStudent = _students.FirstOrDefault(s => s.StudentID == updatedStudent.StudentID);
            if (existingStudent != null)
            {
                existingStudent.Name = updatedStudent.Name;
                existingStudent.Gender = updatedStudent.Gender;
                existingStudent.Age = updatedStudent.Age;
            }
        }

        public void Delete(string studentId)
        {
            var student = _students.FirstOrDefault(s => s.StudentID == studentId);
            if (student != null)
            {
                _students.Remove(student);
            }
        }

        public List<Student> List()
        {
            return _students.OrderBy(s => s.Name).ToList();
        }

        public Student? GetStudentById(string studentId)
        {
            return _students.FirstOrDefault(s => s.StudentID == studentId);
        }
    }
}