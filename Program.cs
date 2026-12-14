
using MusicApp.Data;
using MusicApp.Ui;

namespace MusicApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Database db = new Database();

            UserUi userUi = new UserUi(db);
            SongUi songUi = new SongUi(db);
            PlaylistUi playlistUi = new PlaylistUi(db);

            while (true)
            {
                Console.WriteLine("\n========================");
                Console.WriteLine("       MUSIC APP");
                Console.WriteLine("========================");

                Console.WriteLine("1. User menu");
                Console.WriteLine("2. Music library");
                Console.WriteLine("3. Playlists");
                Console.WriteLine("4. Exit");

                if (Storage.IsAuthorized)
                    Console.WriteLine($"Logged in as: {Storage.GetUser().Username}");
                else
                    Console.WriteLine("Not logged in");

                Console.Write("\nChoose: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        userUi.Run();
                        break;

                    case "2":
                        songUi.Run();
                        break;

                    case "3":
                        playlistUi.Run();
                        break;

                    case "4":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
