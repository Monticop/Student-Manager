using System.ComponentModel.DataAnnotations;

namespace CampusLink.Models
{
    public class Student : Person
    {
        public string StudentID { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Course { get; set; } = "";
    }
}
