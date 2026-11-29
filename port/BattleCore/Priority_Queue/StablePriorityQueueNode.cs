
namespace Priority_Queue;

public class StablePriorityQueueNode : FastPriorityQueueNode
{
	public long InsertionIndex
	{
		// RVA 0xC225F0
		get
		{
			return _InsertionIndex_k__BackingField;
		}
		// RVA 0xC225F8
		internal set
		{
			_InsertionIndex_k__BackingField = value;
		}
	}

	// RVA 0xC22600
	public StablePriorityQueueNode()
	{

	}

	// @@new StablePriorityQueueNode: private long _InsertionIndex_k__BackingField;
	private long _InsertionIndex_k__BackingField;
	// @@end
}
