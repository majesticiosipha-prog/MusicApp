
namespace MusicApp.Models
{
    internal class User
    {
        private static int _counter = 1;

        public int Id { get; private set; }
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;

        private User()
        {
            Id = _counter++;
        }

        public static User Create(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("username cannot be empty.");

            if (username.Length <= 2 || username.Length >= 40)
                throw new Exception("username must be greater than 2 and lower than 40.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("password cannot be empty.");

            if (password.Length < 6 || password.Length >= 40)
                throw new Exception("password must be greater than 5 and lower than 40.");

            return new User
            {
                Username = username,
                Password = password
            };
        }

        public override string ToString()
        {
            return $"ID: {Id} | Username: {Username}";
        }
    }
}

