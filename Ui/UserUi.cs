
using MusicApp.Data;
using MusicApp.Services;

namespace MusicApp.Ui
{
    internal class UserUi
    {
        private readonly UserServices _services;

        public UserUi(Database db)
        {
            _services = new UserServices(db);
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== USER MENU ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Logout");
                Console.WriteLine("x. Back");

                Console.Write("Choose: ");
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Register();
                            break;

                        case "2":
                            Login();
                            break;

                        case "3":
                            _services.Logout();
                            break;

                        case "x":
                            return;

                        default:
                            Console.WriteLine("invalid option.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void Register()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            _services.Register(username, password);
        }

        private void Login()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            _services.Login(username, password);
        }
    }
}
