using System.Text;
using System.Security.Cryptography;


namespace studio_portal_apis.Services
{
    public static class PasswordHelper
    {
        public static string HashPassword(string password)
        {
            using SHA256 sha= SHA256.Create();
            var bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password) );
            return Convert.ToBase64String( bytes );
        }
    }
}
