
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services
{
    internal class SongServices
    {
        private readonly Database _db;

        public SongServices(Database db)
        {
            _db = db;
        }

        public void EnsureStarterSongs()
        {
            var userId = Storage.GetUserId();

            if (_db.Songs.Any(song => song.UserId == userId))
                return;

            var starterSongs = new (string Title, string Artist, int Duration)[]
            {
                ("Walk", "Pantera", 313),
                ("Cowboys from Hell", "Pantera", 250),
                ("Raining Blood", "Slayer", 252),
                ("Angel of Death", "Slayer", 291),
                ("Enter Sandman", "Metallica", 331),
                ("Master of Puppets", "Metallica", 515),
                ("Holy Wars... The Punishment Due", "Megadeth", 392),
                ("Symphony of Destruction", "Megadeth", 247)
            };

            foreach (var song in starterSongs)
            {
                _db.Songs.Add(Song.Create(
                    song.Title,
                    song.Artist,
                    "Metal",
                    song.Duration,
                    userId));
            }
        }

        public void Create(
            string title,
            string artist,
            string genre,
            int duration)
        {
            var userId = Storage.GetUserId();

            var song = Song.Create(
                title,
                artist,
                genre,
                duration,
                userId);

            _db.Songs.Add(song);

            Console.WriteLine("song added successfully.");
        }

        public void Delete(int id)
        {
            var userId = Storage.GetUserId();

            var song = _db.Songs.FirstOrDefault(s => s.Id == id);

            if (song == null)
                throw new Exception("song not found.");

            if (song.UserId != userId)
                throw new Exception("you cannot delete this song.");

            _db.Songs.Remove(song);

            foreach (var playlist in _db.Playlists)
            {
                playlist.SongIds.Remove(id);
            }

            Console.WriteLine("song deleted successfully.");
        }

        public void Update(int id)
        {
            var userId = Storage.GetUserId();

            var song = _db.Songs.FirstOrDefault(s => s.Id == id);

            if (song == null)
                throw new Exception("song not found.");

            if (song.UserId != userId)
                throw new Exception("you cannot update this song.");

            Console.Write("New title: ");
            string title = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(title))
                song.SetTitle(title);

            Console.Write("New artist: ");
            string artist = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(artist))
                song.SetArtist(artist);

            Console.Write("New genre: ");
            string genre = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(genre))
                song.SetGenre(genre);

            Console.Write("New duration in seconds (0 to skip): ");
            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                if (!int.TryParse(input, out int duration))
                    throw new Exception("invalid duration.");

                if (duration != 0)
                    song.SetDuration(duration);
            }

            Console.WriteLine("song updated successfully.");
        }

        public void Show()
        {
            if (_db.Songs.Count == 0)
                throw new Exception("library is empty.");

            _db.Songs.ForEach(s => Console.WriteLine(s));
        }

        public void SearchByTitle(string title)
        {
            var songs = _db.Songs
                .Where(s => s.Title.Contains(
                    title,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (songs.Count == 0)
                throw new Exception("no songs found.");

            songs.ForEach(s => Console.WriteLine(s));
        }

        public void SearchByArtist(string artist)
        {
            var songs = _db.Songs
                .Where(s => s.Artist.Contains(
                    artist,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (songs.Count == 0)
                throw new Exception("no songs found.");

            songs.ForEach(s => Console.WriteLine(s));
        }
    }
}
