
namespace Priority_Queue;

public class FastPriorityQueueNode
{
	public float Priority
	{
		// RVA 0xC225C8
		get
		{
			return _Priority_k__BackingField;
		}
		// RVA 0xC225D0
		protected internal set
		{
			_Priority_k__BackingField = value;
		}
	}

	public int QueueIndex
	{
		// RVA 0xC225D8
		get
		{
			return _QueueIndex_k__BackingField;
		}
		// RVA 0xC225E0
		internal set
		{
			_QueueIndex_k__BackingField = value;
		}
	}

	// RVA 0xC225E8
	public FastPriorityQueueNode()
	{

	}

	// @@new FastPriorityQueueNode: private float _Priority_k__BackingField;
	private float _Priority_k__BackingField;
	// @@end

	// @@new FastPriorityQueueNode: private int _QueueIndex_k__BackingField;
	private int _QueueIndex_k__BackingField;
	// @@end
}
