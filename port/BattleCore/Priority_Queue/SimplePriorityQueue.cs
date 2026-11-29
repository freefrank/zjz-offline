using System.Collections;
using System.Collections.Generic;

namespace Priority_Queue;

public sealed class SimplePriorityQueue<T> : IPriorityQueue<T>, IEnumerable<T>, IEnumerable
{
	private class SimpleNode : StablePriorityQueueNode
	{
		public T Data
		{
			get
			{
				//IL_0002: Expected VT, but got Obj
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public SimpleNode(T data)
		{
			throw null;
		}
	}

	private const int INITIAL_QUEUE_SIZE = 10;

	private readonly StablePriorityQueue<SimpleNode> _queue;

	public int Count
	{
		get
		{
			throw null;
		}
	}

	public T First
	{
		get
		{
			//IL_0002: Expected VT, but got Obj
			throw null;
		}
	}

	public SimplePriorityQueue()
	{
		throw null;
	}

	private SimpleNode GetExistingNode(T item)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public bool Contains(T item)
	{
		throw null;
	}

	public T Dequeue()
	{
		//IL_0002: Expected VT, but got Obj
		throw null;
	}

	public void Enqueue(T item, float priority)
	{
		lock (_queue)
		{
			SimpleNode node = new SimpleNode(item);
			if (_queue.Count == _queue.MaxSize)
			{
				_queue.Resize((_queue.MaxSize << 1) | 1);
			}
			_queue.Enqueue(node, priority);
		}
	}

	public void Remove(T item)
	{
		throw null;
	}

	public void UpdatePriority(T item, float priority)
	{
		throw null;
	}

	public IEnumerator<T> GetEnumerator()
	{
		throw null;
	}

	IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		throw null;
	}

	public bool IsValidQueue()
	{
		throw null;
	}
}
