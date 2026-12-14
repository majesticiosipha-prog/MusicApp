
namespace MusicApp.Models
{
    internal class Song
    {
        private static int _counter = 1;

        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Artist { get; private set; } = string.Empty;
        public string Genre { get; private set; } = string.Empty;
        public int Duration { get; private set; }
        public int UserId { get; private set; }

        private Song()
        {
            Id = _counter++;
        }

        public static Song Create(
            string title,
            string artist,
            string genre,
            int duration,
            int userId)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                title.Length <= 2 || title.Length >= 60)
                throw new Exception("invalid song title.");

            if (string.IsNullOrWhiteSpace(artist) ||
                artist.Length <= 2 || artist.Length >= 60)
                throw new Exception("invalid artist name.");

            if (string.IsNullOrWhiteSpace(genre) ||
                genre.Length <= 2 || genre.Length >= 30)
                throw new Exception("invalid genre.");

            if (duration <= 0 || duration > 3600)
                throw new Exception("duration must be between 1 and 3600 seconds.");

            if (userId <= 0)
                throw new Exception("invalid user ID.");

            return new Song
            {
                Title = title,
                Artist = artist,
                Genre = genre,
                Duration = duration,
                UserId = userId
            };
        }

        public void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                title.Length <= 2 || title.Length >= 60)
                throw new Exception("invalid title.");

            Title = title;
        }

        public void SetArtist(string artist)
        {
            if (string.IsNullOrWhiteSpace(artist) ||
                artist.Length <= 2 || artist.Length >= 60)
                throw new Exception("invalid artist.");

            Artist = artist;
        }

        public void SetGenre(string genre)
        {
            if (string.IsNullOrWhiteSpace(genre) ||
                genre.Length <= 2 || genre.Length >= 30)
                throw new Exception("invalid genre.");

            Genre = genre;
        }

        public void SetDuration(int duration)
        {
            if (duration <= 0 || duration > 3600)
                throw new Exception("invalid duration.");

            Duration = duration;
        }

        public override string ToString()
        {
            TimeSpan time = TimeSpan.FromSeconds(Duration);

            return $"ID: {Id} | {Title} - {Artist} | Genre: {Genre} | Duration: {time:mm\\:ss}";
        }
    }
}
