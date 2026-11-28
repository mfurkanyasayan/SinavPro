using NETCore.Encrypt;

namespace SinavPro.Helpers
{
    /// <summary>
    /// MD5 + Salt ile parola hashleme (NETCore.Encrypt).
    /// Hash = MD5( parola + Salt )
    /// </summary>
    public static class PasswordHelper
    {
        // Salt değeri: gerçek projede appsettings / user-secrets içinde tutulmalıdır.
        public const string Salt = "SinavPro_2026_#Salt!";

        public static string MD5Hash(string password)
        {
            return EncryptProvider.Md5(password + Salt);
        }
    }

    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string User = "User";
    }
}
