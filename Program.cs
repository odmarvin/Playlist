using PlaylistCircular.Models;
using PlaylistCircular.Services;

namespace PlaylistCircular
{
	internal class Program
	{
		static void Main(string[] args)
		{
			var playlist = new Playlist();
			bool running = true;

			Console.WriteLine("PLAYLIST \n");
            playlist.AddLast(new Song("Bohemian Rhapsody", "Queen", 354));
            playlist.AddLast(new Song("Stairway to Heaven", "Led Zeppelin", 482));
            playlist.AddLast(new Song("Hotel California", "Eagles", 391));
            playlist.AddLast(new Song("Imagine", "John Lennon", 183));
            playlist.AddLast(new Song("Smells Like Teen Spirit", "Nirvana", 301));

            while (running)
			{
				MostrarMenu();
				string opcion = Console.ReadLine() ?? "";

				Console.WriteLine();

				switch (opcion)
				{
					case "1":
						AgregarCancion(playlist);
						break;
					case "2":
						EliminarCancion(playlist);
						break;
					case "3":
						MostrarNext(playlist);
						break;
					case "4":
						MostrarPrev(playlist);
						break;
					case "5":
						AplicarShuffle(playlist);
						break;
					case "6":
						ExportarJSON(playlist);
						break;
					case "7":
						MostrarTodasLasCanciones(playlist);
						break;
					case "8":
						running = false;
						Console.WriteLine("¡Hasta luego!");
						break;
					default:
						Console.WriteLine("Opción inválida. Intente de nuevo.");
						break;
				}

				if (running)
				{
					Console.WriteLine("\nPresione cualquier tecla para continuar...");
					Console.ReadKey();
					Console.Clear();
				}
			}
		}

		static void MostrarMenu()
		{
			Console.WriteLine("  1. Agregar canción");
			Console.WriteLine("  2. Eliminar canción");
			Console.WriteLine("  3. Next (siguiente canción)");
			Console.WriteLine("  4. Prev (canción anterior)");
			Console.WriteLine("  5. Shuffle (mezclar playlist)");
			Console.WriteLine("  6. Exportar a JSON");
			Console.WriteLine("  7. Ver todas las canciones");
			Console.WriteLine("  8. Salir");
			Console.WriteLine("══════════════════════════════════");
			Console.Write("Seleccione una opción: ");
		}

		static void AgregarCancion(Playlist playlist)
		{
			Console.WriteLine("AGREGAR CANCIÓN");
			Console.WriteLine();

			Console.Write("Título: ");
			string titulo = Console.ReadLine() ?? "";

			if (string.IsNullOrWhiteSpace(titulo))
			{
				Console.WriteLine("Error: El título no puede estar vacío.");
				return;
			}

			Console.Write("Artista: ");
			string artista = Console.ReadLine() ?? "";

			if (string.IsNullOrWhiteSpace(artista))
			{
				Console.WriteLine("Error: El artista no puede estar vacío.");
				return;
			}

			Console.Write("Duración en segundos: ");
			if (!int.TryParse(Console.ReadLine(), out int duracion) || duracion <= 0)
			{
				Console.WriteLine("Error: La duración debe ser un número positivo.");
				return;
			}

			var cancion = new Song(titulo, artista, duracion);
			playlist.AddLast(cancion);

			Console.WriteLine();
			Console.WriteLine($"Canción agregada: {cancion}");
			Console.WriteLine($"Total de canciones en playlist: {playlist.Count}");
		}

		static void EliminarCancion(Playlist playlist)
		{
			Console.WriteLine("ELIMINAR CANCIÓN");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía. No hay canciones para eliminar.");
				return;
			}

			var canciones = playlist.GetAllSongs();
			Console.WriteLine("Canciones en la playlist:");
			Console.WriteLine();

			for (int i = 0; i < canciones.Count; i++)
			{
				Console.WriteLine($"  {i + 1}. {canciones[i]}");
			}

			Console.WriteLine();
			Console.Write("Ingrese el número de la canción a eliminar (0 para cancelar): ");

			if (!int.TryParse(Console.ReadLine(), out int numero))
			{
				Console.WriteLine("Error: Debe ingresar un número válido.");
				return;
			}

			if (numero == 0)
			{
				Console.WriteLine("Operación cancelada.");
				return;
			}

			if (numero < 1 || numero > canciones.Count)
			{
				Console.WriteLine("Error: Número fuera de rango.");
				return;
			}

			var cancionAEliminar = canciones[numero - 1];
			playlist.RemoveById(cancionAEliminar.Id);

			Console.WriteLine();
			Console.WriteLine($"Canción eliminada: {cancionAEliminar.Title}");
			Console.WriteLine($"Total de canciones en playlist: {playlist.Count}");
		}

		static void MostrarNext(Playlist playlist)
		{
			Console.WriteLine("NEXT");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía. Agregue canciones primero.");
				return;
			}

			var actual = playlist.GetCurrent();
			Console.WriteLine($"Canción actual: {actual}");
			Console.WriteLine();

			var siguiente = playlist.Next();
			Console.WriteLine($"Avanzando a: {siguiente}");
		}

		static void MostrarPrev(Playlist playlist)
		{
			Console.WriteLine("PREV");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía. Agregue canciones primero.");
				return;
			}

			var actual = playlist.GetCurrent();
			Console.WriteLine($"Canción actual: {actual}");
			Console.WriteLine();

			var anterior = playlist.Prev();
			Console.WriteLine($"Retrocediendo a: {anterior}");
		}

		static void AplicarShuffle(Playlist playlist)
		{
			Console.WriteLine("SHUFFLE");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía. Agregue canciones primero.");
				return;
			}

			if (playlist.Count < 2)
			{
				Console.WriteLine("Se necesitan al menos 2 canciones para aplicar shuffle.");
				return;
			}

			int seed;
				seed = new Random().Next();


			Console.WriteLine();
			Console.WriteLine("Orden antes del shuffle:");
			var antesDelShuffle = playlist.GetAllSongs();
			for (int i = 0; i < antesDelShuffle.Count; i++)
			{
				Console.WriteLine($"  {i + 1}. {antesDelShuffle[i].Title}");
			}

			playlist.Shuffle(seed);
			Console.WriteLine();
			Console.WriteLine("Orden después del shuffle:");
			var despuesDelShuffle = playlist.GetAllSongs();
			for (int i = 0; i < despuesDelShuffle.Count; i++)
			{
				Console.WriteLine($"  {i + 1}. {despuesDelShuffle[i].Title}");
			}
		}

		static void ExportarJSON(Playlist playlist)
		{
			Console.WriteLine("EXPORTAR A JSON");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía. No hay nada que exportar.");
				return;
			}

			string json = playlist.ExportToJson();
			Console.WriteLine(json);
		}

		static void MostrarTodasLasCanciones(Playlist playlist)
		{
			Console.WriteLine("─── TODAS LAS CANCIONES ───");
			Console.WriteLine();

			if (playlist.IsEmpty)
			{
				Console.WriteLine("La playlist está vacía.");
				return;
			}

			var canciones = playlist.GetAllSongs();
			var actual = playlist.GetCurrent();

			Console.WriteLine($"Total de canciones: {playlist.Count}");
			Console.WriteLine();

			for (int i = 0; i < canciones.Count; i++)
			{
				string marcador = canciones[i].Id == actual?.Id ? "" : " ";
				Console.WriteLine($"  {marcador} {i + 1}. {canciones[i]}");
			}

		}
	}
}
