using System.Collections.Generic;

namespace BattleManager;

public struct PathResult
{
	public List<Point> Waypoints
	{
		// RVA 0xAB6D28
		get
		{
			return _Waypoints_k__BackingField;
		}
		// RVA 0xAB6D30
		set
		{
			_Waypoints_k__BackingField = value;
		}
	}

	public bool Result
	{
		// RVA 0xAB6D38
		get
		{
			return _Result_k__BackingField;
		}
		// RVA 0xAB6D40
		set
		{
			_Result_k__BackingField = value;
		}
	}

	// @@new PathResult: private List<Point> _Waypoints_k__BackingField;
	private List<Point> _Waypoints_k__BackingField;
	private bool _Result_k__BackingField;
	// @@end
}
