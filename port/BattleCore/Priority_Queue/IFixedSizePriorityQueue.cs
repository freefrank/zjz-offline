using System.Collections;
using System.Collections.Generic;

namespace Priority_Queue;

internal interface IFixedSizePriorityQueue<TItem> : IPriorityQueue<TItem>, IEnumerable<TItem>, IEnumerable
{
	int MaxSize
	{
		get;
	}

	void Resize(int maxNodes);
}
