
namespace BattleManager;

public class BinaryHeapM
{
	private struct Tuple
	{
		public uint F;

		public PathNode node;

		// RVA 0xAB69DC
		public Tuple(uint f, PathNode node)
		{
			F = f;
			this.node = node;
		}
	}

	public int numberOfItems;

	public float growthFactor;

	private const int D = 4;

	private const bool SortGScores = true;

	private Tuple[] binaryHeap;

	// RVA 0xD31978
	public BinaryHeapM(int numberOfElements)
	{
		growthFactor = 2f;
		binaryHeap = new Tuple[numberOfElements];
		numberOfItems = 0;
	}

	// RVA 0xD319F4
	public void Clear()
	{
		numberOfItems = 0;
	}

	// RVA 0xD319FC
	internal PathNode GetNode(int i)
	{
		return binaryHeap[i].node;
	}

	// RVA 0xD31A50
	internal void SetF(int i, uint f)
	{
		binaryHeap[i].F = f;
	}

	// RVA 0xD31AB0
	public void Add(PathNode node)
	{
		// PORT-CHECK: the clean pseudo-C lost several loop/branch conditions of this method (copy-loop bound, equality test of the parent tie-break); they were recovered from data/re/decomp (raw) and match the A* BinaryHeapM source
		if (node == null)
		{
			throw new System.ArgumentNullException("node");
		}
		if (numberOfItems == binaryHeap.Length)
		{
			int newSize = System.Math.Max(binaryHeap.Length + 4, (int)System.Math.Round((double)(growthFactor * (float)binaryHeap.Length)));
			if (newSize > 0x40000)
			{
				throw new System.Exception("Binary Heap Size really large (2^18). A heap size this large is probably the cause of pathfinding running in an infinite loop. \nRemove this check (in BinaryHeap.cs) if you are sure that it is not caused by a bug");
			}
			Tuple[] tmp = new Tuple[newSize];
			for (int i = 0; i < binaryHeap.Length; i++)
			{
				tmp[i] = binaryHeap[i];
			}
			binaryHeap = tmp;
		}
		Tuple obj = new Tuple(node.F, node);
		binaryHeap[numberOfItems] = obj;
		int bubbleIndex = numberOfItems;
		uint nodeF = node.F;
		uint nodeG = node.G;
		while (bubbleIndex != 0)
		{
			int parentIndex = (bubbleIndex - 1) / 4;
			if (binaryHeap[parentIndex].F <= nodeF)
			{
				if (nodeF != binaryHeap[parentIndex].F)
				{
					break;
				}
				if (nodeG <= binaryHeap[parentIndex].node.G)
				{
					break;
				}
			}
			binaryHeap[bubbleIndex] = binaryHeap[parentIndex];
			binaryHeap[parentIndex] = obj;
			bubbleIndex = parentIndex;
		}
		numberOfItems = numberOfItems + 1;
	}

	// RVA 0xD31F68
	public PathNode Remove()
	{
		numberOfItems = numberOfItems - 1;
		PathNode returnItem = binaryHeap[0].node;
		binaryHeap[0] = binaryHeap[numberOfItems];
		int swapItem = 0;
		int parent;
		do
		{
			parent = swapItem;
			uint swapF = binaryHeap[swapItem].F;
			int pd = parent * 4;
			if (pd + 1 <= numberOfItems)
			{
				if (binaryHeap[pd + 1].F < swapF)
				{
					swapF = binaryHeap[pd + 1].F;
					swapItem = pd + 1;
				}
				else if (binaryHeap[pd + 1].F == swapF && binaryHeap[pd + 1].node.G < binaryHeap[swapItem].node.G)
				{
					swapF = binaryHeap[pd + 1].F;
					swapItem = pd + 1;
				}
			}
			if (pd + 1 < numberOfItems)
			{
				if (binaryHeap[pd + 2].F < swapF)
				{
					swapF = binaryHeap[pd + 2].F;
					swapItem = pd + 2;
				}
				else if (binaryHeap[pd + 2].F == swapF && binaryHeap[pd + 2].node.G < binaryHeap[swapItem].node.G)
				{
					swapF = binaryHeap[pd + 2].F;
					swapItem = pd + 2;
				}
			}
			if (pd + 3 <= numberOfItems)
			{
				if (binaryHeap[pd + 3].F < swapF)
				{
					swapF = binaryHeap[pd + 3].F;
					swapItem = pd + 3;
				}
				else if (binaryHeap[pd + 3].F == swapF && binaryHeap[pd + 3].node.G < binaryHeap[swapItem].node.G)
				{
					swapF = binaryHeap[pd + 3].F;
					swapItem = pd + 3;
				}
			}
			if (pd + 4 <= numberOfItems)
			{
				if (binaryHeap[pd + 4].F < swapF)
				{
					swapItem = pd + 4;
				}
				else if (binaryHeap[pd + 4].F == swapF && binaryHeap[pd + 4].node.G < binaryHeap[swapItem].node.G)
				{
					swapItem = pd + 4;
				}
			}
			if (parent == swapItem)
			{
				return returnItem;
			}
			Tuple tmpTuple = binaryHeap[parent];
			binaryHeap[parent] = binaryHeap[swapItem];
			binaryHeap[swapItem] = tmpTuple;
		} while (true);
	}

	// RVA 0xD3272C
	private void Validate()
	{
		// PORT-CHECK: the pseudo-C continues with an inlined Rebuild after the throw (decompiler flow confusion); only the validation loop is the method body
		for (int i = 1; i < numberOfItems; i++)
		{
			int parentIndex = (i - 1) / 4;
			if (binaryHeap[i].F < binaryHeap[parentIndex].F)
			{
				object[] args = new object[9];
				args[0] = "Invalid state at ";
				args[1] = i;
				args[2] = ":";
				args[3] = parentIndex;
				args[4] = " ( ";
				args[5] = binaryHeap[parentIndex].F;
				args[6] = " > ";
				args[7] = binaryHeap[i].F;
				args[8] = " ) ";
				throw new System.Exception(string.Concat(args));
			}
		}
	}

	// RVA 0xD32AD0
	public void Rebuild()
	{
		// PORT-CHECK: the F comparison of the sift-up was lost in the clean pseudo-C; recovered from the raw decomp (break when parent.F <= value.F)
		for (int i = 2; i < numberOfItems; i++)
		{
			int bubbleIndex = i;
			Tuple tmpValue = binaryHeap[i];
			uint tmpValueF = tmpValue.F;
			while (bubbleIndex != 1)
			{
				int parentIndex = bubbleIndex / 4;
				if (binaryHeap[parentIndex].F <= tmpValueF)
				{
					break;
				}
				binaryHeap[bubbleIndex] = binaryHeap[parentIndex];
				binaryHeap[parentIndex] = tmpValue;
				bubbleIndex = parentIndex;
			}
		}
	}
}
