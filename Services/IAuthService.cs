namespace CampusLink.Services
{
    public interface IAuthService
    {
        bool ValidateLogin(string username, string password);
        void Logout();
        bool IsLoggedIn();
    }
}