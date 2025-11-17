using CampusLink.Models;

namespace CampusLink.Services
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student GetStudentById(string studentId);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(string studentId);
        int GetStudentCount();
    }
}