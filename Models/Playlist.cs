
namespace MusicApp.Models
{
    internal class Playlist
    {
        private static int _counter = 1;

        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public int UserId { get; private set; }
        public List<int> SongIds { get; private set; } = new();

        private Playlist()
        {
            Id = _counter++;
        }

        public static Playlist Create(string name, int userId)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                name.Length <= 2 || name.Length >= 40)
                throw new Exception("invalid playlist name.");

            if (userId <= 0)
                throw new Exception("invalid user ID.");

            return new Playlist
            {
                Name = name,
                UserId = userId
            };
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                name.Length <= 2 || name.Length >= 40)
                throw new Exception("invalid playlist name.");

            Name = name;
        }

        public void AddSong(int songId)
        {
            if (SongIds.Contains(songId))
                throw new Exception("song already exists in this playlist.");

            SongIds.Add(songId);
        }

        public void RemoveSong(int songId)
        {
            if (!SongIds.Remove(songId))
                throw new Exception("song not found in playlist.");
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Songs: {SongIds.Count}";
        }
    }
}
