using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PlaylistCircular.CircularLinked;
using PlaylistCircular.Models;

namespace PlaylistCircular.Services
{
	internal class Playlist
	{
		private readonly CircularLinkedList<Song> songs;

		public int Count => songs.Count;
		public bool IsEmpty => songs.IsEmpty;

		public Playlist()
		{
			songs = new CircularLinkedList<Song>();
		}

		public void AddLast(Song song)
		{
			if (song is null)
				throw new ArgumentNullException(nameof(song));

			songs.AddLast(song);
		}

		public bool RemoveById(Guid id)
		{
			return songs.Remove(s => s.Id == id);
		}

		public Song? Next()
		{
			return songs.Next();
		}

		public Song? Prev()
		{
			return songs.Prev();
		}

		public Song? GetCurrent()
		{
			return songs.GetCurrent();
		}

		public void Shuffle(int seed)
		{
			songs.Shuffle(seed);
		}

		public string ExportToJson()
		{
			var titles = songs.ToList().Select(s => s.Title).ToList();
			return JsonSerializer.Serialize(titles, new JsonSerializerOptions { WriteIndented = true });
		}

		public List<Song> GetAllSongs()
		{
			return songs.ToList();
		}
	}
}
