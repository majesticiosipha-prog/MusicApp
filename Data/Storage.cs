using MusicApp.Models;

namespace MusicApp.Data
{
    internal static class Storage
    {
        public static User? User { get; private set; }
        public static bool IsAuthorized => User != null;

        public static void SetUser(User user) => User = user;
        public static void RemoveUser() => User = null;

        public static int GetUserId() => GetUser().Id;

        public static User GetUser()
        {
            if (User == null)
                throw new Exception("User is not authorized.");

            return User;
        }
    }
}