using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Priority_Queue;

public sealed class FastPriorityQueue<T> : IFixedSizePriorityQueue<T>, IPriorityQueue<T>, IEnumerable<T>, IEnumerable where T : FastPriorityQueueNode
{

	private int _numNodes;

	private T[] _nodes;

	public int Count
	{
		get
		{
			throw null;
		}
	}

	public int MaxSize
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
			throw null;
		}
	}

	public FastPriorityQueue(int maxNodes)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public bool Contains(T node)
	{
		throw null;
	}

	public void Enqueue(T node, float priority)
	{
		throw null;
	}

	private void Swap(T node1, T node2)
	{
		throw null;
	}

	private void CascadeUp(T node)
	{
		throw null;
	}

	private void CascadeDown(T node)
	{
		throw null;
	}

	private bool HasHigherPriority(T higher, T lower)
	{
		throw null;
	}

	public T Dequeue()
	{
		throw null;
	}

	public void Resize(int maxNodes)
	{
		throw null;
	}

	public void UpdatePriority(T node, float priority)
	{
		throw null;
	}

	private void OnNodeUpdated(T node)
	{
		throw null;
	}

	public void Remove(T node)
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
