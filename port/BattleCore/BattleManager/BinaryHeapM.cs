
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
			throw null;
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
		throw null;
	}

	// RVA 0xD319F4
	public void Clear()
	{
		throw null;
	}

	// RVA 0xD319FC
	internal PathNode GetNode(int i)
	{
		throw null;
	}

	// RVA 0xD31A50
	internal void SetF(int i, uint f)
	{
		throw null;
	}

	// RVA 0xD31AB0
	public void Add(PathNode node)
	{
		throw null;
	}

	// RVA 0xD31F68
	public PathNode Remove()
	{
		throw null;
	}

	// RVA 0xD3272C
	private void Validate()
	{
		throw null;
	}

	// RVA 0xD32AD0
	public void Rebuild()
	{
		throw null;
	}
}
