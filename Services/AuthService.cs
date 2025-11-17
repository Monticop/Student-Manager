using Microsoft.AspNetCore.Http;

namespace CampusLink.Services
{
    public class AuthService : IAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "TeacherLoggedIn";

        // Hardcoded teacher credentials (for demo purposes)
        private readonly Dictionary<string, string> _teachers = new()
        {
            { "teacher", "password123" },
            { "admin", "admin123" },
            { "staff", "staff123" }
        };

        public AuthService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool ValidateLogin(string username, string password)
        {
            if (_teachers.ContainsKey(username.ToLower()) && 
                _teachers[username.ToLower()] == password)
            {
                _httpContextAccessor.HttpContext.Session.SetString(SessionKey, "true");
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _httpContextAccessor.HttpContext.Session.Remove(SessionKey);
        }

        public bool IsLoggedIn()
        {
            return _httpContextAccessor.HttpContext.Session.GetString(SessionKey) == "true";
        }
    }
}