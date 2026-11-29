using BattleManager.Matrix2D;

namespace BattleManager;

public class TransformComponent : ActorComponent
{
	private float _radius;

	private C2DMatrix _worldToLocal;

	private C2DMatrix _localToWorld;

	private bool _isDirty;

	private Vector3 _position;

	private Vector3 _heading;

	private Vector3 _siding;

	public Vector3 Position
	{
		// RVA 0xDA5BAC
		get
		{
			throw null;
		}
		// RVA 0xDA7E40
		set
		{
			throw null;
		}
	}

	public Vector3 Heading
	{
		// RVA 0xDA8008
		get
		{
			throw null;
		}
		// RVA 0xDA8014
		set
		{
			throw null;
		}
	}

	public Vector3 Siding
	{
		// RVA 0xDA8028
		get
		{
			throw null;
		}
		// RVA 0xDA8034
		set
		{
			throw null;
		}
	}

	public Vector3 SmoothHeading
	{
		// RVA 0xDA8048
		get
		{
			throw null;
		}
		// RVA 0xDA8054
		set
		{
			throw null;
		}
	}

	public float Radius
	{
		// RVA 0xDA8060
		get
		{
			throw null;
		}
	}

	public C2DMatrix WorldToLocal
	{
		// RVA 0xDA8068
		get
		{
			throw null;
		}
	}

	public C2DMatrix LocalToWorld
	{
		// RVA 0xDA8228
		get
		{
			throw null;
		}
	}

	// RVA 0xDA8308
	public override void Init()
	{
		throw null;
	}

	// RVA 0xDA8310
	public void LookAt(TransformComponent other)
	{
		throw null;
	}

	// RVA 0xDA8520
	public void SetRadius(float radius)
	{
		throw null;
	}

	// RVA 0xDA8528
	public TransformComponent()
	{
		throw null;
	}
}
