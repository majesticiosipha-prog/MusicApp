
using MusicApp.Data;
using MusicApp.Services;

namespace MusicApp.Ui
{
    internal class PlaylistUi
    {
        private readonly PlaylistServices _services;

        public PlaylistUi(Database db)
        {
            _services = new PlaylistServices(db);
        }

        public void Run()
        {
            if (!Storage.IsAuthorized)
            {
                Console.WriteLine("Login first.");
                return;
            }

            while (true)
            {
                Console.WriteLine("\n=== PLAYLIST MENU ===");
                Console.WriteLine("1. Create playlist");
                Console.WriteLine("2. Delete playlist");
                Console.WriteLine("3. Update playlist");
                Console.WriteLine("4. Show playlists");
                Console.WriteLine("5. Add song");
                Console.WriteLine("6. Remove song");
                Console.WriteLine("7. Show playlist songs");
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
                            Console.Write("Playlist ID: ");
                            _services.Delete(ReadId());
                            break;

                        case "3":
                            Console.Write("Playlist ID: ");
                            int updateId = ReadId();

                            Console.Write("New name: ");
                            string name = Console.ReadLine() ?? "";

                            _services.Update(updateId, name);
                            break;

                        case "4":
                            _services.Show();
                            break;

                        case "5":
                            Console.Write("Playlist ID: ");
                            int playlistId = ReadId();

                            Console.Write("Song ID: ");
                            int songId = ReadId();

                            _services.AddSong(playlistId, songId);
                            break;

                        case "6":
                            Console.Write("Playlist ID: ");
                            int removePlaylistId = ReadId();

                            Console.Write("Song ID: ");
                            int removeSongId = ReadId();

                            _services.RemoveSong(
                                removePlaylistId,
                                removeSongId);

                            break;

                        case "7":
                            Console.Write("Playlist ID: ");
                            _services.ShowSongs(ReadId());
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
            Console.Write("Playlist name: ");
            string name = Console.ReadLine() ?? "";

            _services.Create(name);
        }

        private int ReadId()
        {
            if (!int.TryParse(Console.ReadLine(), out int id))
                throw new Exception("invalid ID.");

            return id;
        }
    }
}
