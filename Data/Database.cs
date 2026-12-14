using MusicApp.Models;

namespace MusicApp.Data
{
    internal class Database
    {
        public List<User> Users { get; private set; } = new();
        public List<Song> Songs { get; private set; } = new();
        public List<Playlist> Playlists { get; private set; } = new();
    }
}