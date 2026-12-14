
using MusicApp.Data;
using MusicApp.Models;

namespace MusicApp.Services
{
    internal class PlaylistServices
    {
        private readonly Database _db;

        public PlaylistServices(Database db)
        {
            _db = db;
        }

        public void Create(string name)
        {
            var userId = Storage.GetUserId();

            var playlist = Playlist.Create(name, userId);

            _db.Playlists.Add(playlist);

            Console.WriteLine("playlist created successfully.");
        }

        public void Delete(int id)
        {
            var userId = Storage.GetUserId();

            var playlist = _db.Playlists.FirstOrDefault(p =>
                p.Id == id && p.UserId == userId);

            if (playlist == null)
                throw new Exception("playlist not found.");

            _db.Playlists.Remove(playlist);

            Console.WriteLine("playlist deleted successfully.");
        }

        public void Update(int id, string name)
        {
            var userId = Storage.GetUserId();

            var playlist = _db.Playlists.FirstOrDefault(p =>
                p.Id == id && p.UserId == userId);

            if (playlist == null)
                throw new Exception("playlist not found.");

            playlist.SetName(name);

            Console.WriteLine("playlist updated successfully.");
        }

        public void AddSong(int playlistId, int songId)
        {
            var userId = Storage.GetUserId();

            var playlist = _db.Playlists.FirstOrDefault(p =>
                p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                throw new Exception("playlist not found.");

            var song = _db.Songs.FirstOrDefault(s => s.Id == songId);

            if (song == null)
                throw new Exception("song not found.");

            playlist.AddSong(songId);

            Console.WriteLine("song added to playlist.");
        }

        public void RemoveSong(int playlistId, int songId)
        {
            var userId = Storage.GetUserId();

            var playlist = _db.Playlists.FirstOrDefault(p =>
                p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                throw new Exception("playlist not found.");

            playlist.RemoveSong(songId);

            Console.WriteLine("song removed from playlist.");
        }

        public void Show()
        {
            var userId = Storage.GetUserId();

            var playlists = _db.Playlists
                .Where(p => p.UserId == userId)
                .ToList();

            if (playlists.Count == 0)
                throw new Exception("you don't have any playlists.");

            playlists.ForEach(p => Console.WriteLine(p));
        }

        public void ShowSongs(int playlistId)
        {
            var userId = Storage.GetUserId();

            var playlist = _db.Playlists.FirstOrDefault(p =>
                p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                throw new Exception("playlist not found.");

            var songs = _db.Songs
                .Where(s => playlist.SongIds.Contains(s.Id))
                .ToList();

            if (songs.Count == 0)
                throw new Exception("playlist is empty.");

            songs.ForEach(s => Console.WriteLine(s));
        }
    }
}
