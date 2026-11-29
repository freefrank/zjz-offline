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
			return _numNodes;
		}
	}

	public int MaxSize
	{
		get
		{
			return _nodes.Length - 1;
		}
	}

	public T First
	{
		get
		{
			return _nodes[1];
		}
	}

	public FastPriorityQueue(int maxNodes)
	{
		_numNodes = 0;
		_nodes = new T[maxNodes + 1];
	}

	public void Clear()
	{
		Array.Clear(_nodes, 1, _numNodes);
		_numNodes = 0;
	}

	public bool Contains(T node)
	{
		return _nodes[node.QueueIndex] == node;
	}

	public void Enqueue(T node, float priority)
	{
		node.Priority = priority;
		_numNodes = _numNodes + 1;
		_nodes[_numNodes] = node;
		node.QueueIndex = _numNodes;
		CascadeUp(_nodes[_numNodes]);
	}

	private void Swap(T node1, T node2)
	{
		_nodes[node1.QueueIndex] = node2;
		_nodes[node2.QueueIndex] = node1;
		int queueIndex = node1.QueueIndex;
		node1.QueueIndex = node2.QueueIndex;
		node2.QueueIndex = queueIndex;
	}

	private void CascadeUp(T node)
	{
		while (true)
		{
			int idx = node.QueueIndex;
			if (idx < 2)
			{
				return;
			}
			T parentNode = _nodes[idx / 2];
			if (HasHigherPriority(parentNode, node))
			{
				return;
			}
			Swap(node, parentNode);
		}
	}

	private void CascadeDown(T node)
	{
		int finalQueueIndex = node.QueueIndex;
		while (true)
		{
			T newParent = node;
			int childLeftIndex = 2 * finalQueueIndex;
			if (childLeftIndex > _numNodes)
			{
				node.QueueIndex = finalQueueIndex;
				_nodes[finalQueueIndex] = node;
				return;
			}
			T childLeft = _nodes[childLeftIndex];
			if (HasHigherPriority(childLeft, newParent))
			{
				newParent = childLeft;
			}
			int childRightIndex = childLeftIndex + 1;
			if (childRightIndex <= _numNodes)
			{
				T childRight = _nodes[childRightIndex];
				if (HasHigherPriority(childRight, newParent))
				{
					newParent = childRight;
				}
			}
			if (newParent != node)
			{
				_nodes[finalQueueIndex] = newParent;
				int temp = newParent.QueueIndex;
				newParent.QueueIndex = finalQueueIndex;
				finalQueueIndex = temp;
			}
			else
			{
				node.QueueIndex = finalQueueIndex;
				_nodes[finalQueueIndex] = node;
				return;
			}
		}
	}

	private bool HasHigherPriority(T higher, T lower)
	{
		return higher.Priority < lower.Priority;
	}

	public T Dequeue()
	{
		T returnMe = _nodes[1];
		Remove(returnMe);
		return returnMe;
	}

	public void Resize(int maxNodes)
	{
		T[] newArray = new T[maxNodes + 1];
		int highestIndexToCopy = Math.Min(maxNodes, _numNodes);
		for (int i = 1; i <= highestIndexToCopy; i++)
		{
			newArray[i] = _nodes[i];
		}
		_nodes = newArray;
	}

	public void UpdatePriority(T node, float priority)
	{
		node.Priority = priority;
		OnNodeUpdated(node);
	}

	private void OnNodeUpdated(T node)
	{
		int queueIndex = node.QueueIndex;
		if (queueIndex < 2 || !HasHigherPriority(node, _nodes[queueIndex / 2]))
		{
			CascadeDown(node);
		}
		else
		{
			CascadeUp(node);
		}
	}

	public void Remove(T node)
	{
		int queueIndex = node.QueueIndex;
		if (queueIndex == _numNodes)
		{
			_nodes[queueIndex] = null;
			_numNodes = _numNodes - 1;
			return;
		}
		T formerLastNode = _nodes[_numNodes];
		Swap(node, formerLastNode);
		_nodes[_numNodes] = null;
		_numNodes = _numNodes - 1;
		OnNodeUpdated(formerLastNode);
	}

	public IEnumerator<T> GetEnumerator()
	{
		// compiler-generated iterator <GetEnumerator>d__21 (RVA 0x2022438 creates it)
		for (int i = 1; i <= _numNodes; i++)
		{
			yield return _nodes[i];
		}
	}

	IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool IsValidQueue()
	{
		for (int i = 1; i < _nodes.Length; i++)
		{
			if (_nodes[i] != null)
			{
				int childLeftIndex = 2 * i;
				if (childLeftIndex < _nodes.Length && _nodes[childLeftIndex] != null && HasHigherPriority(_nodes[childLeftIndex], _nodes[i]))
				{
					return false;
				}
				int childRightIndex = childLeftIndex + 1;
				if (childRightIndex < _nodes.Length && _nodes[childRightIndex] != null && HasHigherPriority(_nodes[childRightIndex], _nodes[i]))
				{
					return false;
				}
			}
		}
		return true;
	}
}
