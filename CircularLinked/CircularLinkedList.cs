using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaylistCircular.CircularLinked
{
	internal class CircularLinkedList<T>
	{
		private CircularNode<T>? head;
		private CircularNode<T>? current;

		public int Count { get; private set; }
		public bool IsEmpty => head is null;

		public CircularLinkedList()
		{
			head = null;
			current = null;
			Count = 0;
		}

		public void AddLast(T item)
		{
			var newNode = new CircularNode<T>(item);

			if (head is null)
			{
				head = newNode;
				head.Next = head;
				head.Prev = head;
				current = head;
			}
			else
			{
				var tail = head.Prev;
				tail!.Next = newNode;
				newNode.Prev = tail;
				newNode.Next = head;
				head.Prev = newNode;
			}

			Count++;
		}

		public bool Remove(Predicate<T> match)
		{
			if (head is null)
				return false;

			var node = head;
			do
			{
				if (match(node.Data))
				{
					if (Count == 1)
					{
						head = null;
						current = null;
					}
					else
					{
						node.Prev!.Next = node.Next;
						node.Next!.Prev = node.Prev;

						if (node == head)
							head = node.Next;

						if (node == current)
							current = node.Next;
					}

					Count--;
					return true;
				}

				node = node.Next!;
			} while (node != head);

			return false;
		}

		public T? Next()
		{
			if (current is null)
				return default;

			current = current.Next;
			return current!.Data;
		}

		public T? Prev()
		{
			if (current is null)
				return default;

			current = current.Prev;
			return current!.Data;
		}

		public T? GetCurrent()
		{
			return current is not null ? current.Data : default;
		}

		public List<T> ToList()
		{
			var result = new List<T>();

			if (head is null)
				return result;

			var node = head;
			do
			{
				result.Add(node.Data);
				node = node.Next!;
			} while (node != head);

			return result;
		}

		public void Shuffle(int seed)
		{
			if (Count <= 1)
				return;

			var items = ToList();
			var random = new Random(seed);

			for (int i = items.Count - 1; i > 0; i--)
			{
				int j = random.Next(i + 1);
				var temp = items[i];
				items[i] = items[j];
				items[j] = temp;
			}

			head = null;
			current = null;
			Count = 0;

			foreach (var item in items)
			{
				AddLast(item);
			}
		}
	}
}
