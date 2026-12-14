
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services
{
    internal class UserServices
    {
        private readonly Database _db;

        public UserServices(Database db)
        {
            _db = db;
        }

        public void Register(string username, string password)
        {
            if (_db.Users.Any(u => u.Username == username))
                throw new Exception("username already exists.");

            var user = User.Create(username, password);

            _db.Users.Add(user);

            Console.WriteLine("registration successful.");
        }

        public void Login(string username, string password)
        {
            if (Storage.IsAuthorized)
                throw new Exception("you are already logged in.");

            var user = _db.Users.FirstOrDefault(u =>
                u.Username == username &&
                u.Password == password);

            if (user == null)
                throw new Exception("incorrect username or password.");

            Storage.SetUser(user);

            Console.WriteLine($"welcome, {user.Username}!");
        }

        public void Logout()
        {
            Storage.GetUser();

            Storage.RemoveUser();

            Console.WriteLine("you have logged out.");
        }
    }
}
