
using MusicApp.Data;
using MusicApp.Services;

namespace MusicApp.Ui
{
    internal class SongUi
    {
        private readonly SongServices _services;

        public SongUi(Database db)
        {
            _services = new SongServices(db);
        }

        public void Run()
        {
            if (!Storage.IsAuthorized)
            {
                Console.WriteLine("Login first.");
                return;
            }

            _services.EnsureStarterSongs();

            while (true)
            {
                Console.WriteLine("\n=== SONG MENU ===");
                Console.WriteLine("1. Add song");
                Console.WriteLine("2. Delete song");
                Console.WriteLine("3. Update song");
                Console.WriteLine("4. Show library");
                Console.WriteLine("5. Search by title");
                Console.WriteLine("6. Search by artist");
                Console.WriteLine("x. Back");

                Console.Write("Choose: ");
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Create();
                            break;

                        case "2":
                            Console.Write("Song ID: ");
                            int deleteId = ReadId();
                            _services.Delete(deleteId);
                            break;

                        case "3":
                            Console.Write("Song ID: ");
                            int updateId = ReadId();
                            _services.Update(updateId);
                            break;

                        case "4":
                            _services.Show();
                            break;

                        case "5":
                            Console.Write("Song title: ");
                            string title = Console.ReadLine() ?? "";
                            _services.SearchByTitle(title);
                            break;

                        case "6":
                            Console.Write("Artist name: ");
                            string artist = Console.ReadLine() ?? "";
                            _services.SearchByArtist(artist);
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

        private void Create()
        {
            Console.Write("Song title: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Artist: ");
            string artist = Console.ReadLine() ?? "";

            Console.Write("Genre: ");
            string genre = Console.ReadLine() ?? "";

            Console.Write("Duration in seconds: ");

            if (!int.TryParse(Console.ReadLine(), out int duration))
                throw new Exception("invalid duration.");

            _services.Create(title, artist, genre, duration);
        }

        private int ReadId()
        {
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("invalid ID.");

            return id;
        }
    }
}
