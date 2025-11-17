using CampusLink.Models;

namespace CampusLink.Services
{
    public interface IManageStudents<T> where T : Student
    {
        void Add(T student);
        void Edit(T student);
        void Delete(string studentId);
        List<T> List();
        T? GetStudentById(string studentId);
    }
}