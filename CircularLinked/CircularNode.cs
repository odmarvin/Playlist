using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaylistCircular.CircularLinked
{
	internal class CircularNode<T>
	{
		public T Data;
		public CircularNode<T>? Next;
		public CircularNode<T>? Prev;

		public CircularNode(T data)
		{
			Data = data;
		}
	}
}
