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
			return _position;
		}
		// RVA 0xDA7E40
		set
		{
			_position.X = value.X;
			_position.Y = value.Y;
			_position.Z = value.Z;
			_isDirty = true;
		}
	}

	public Vector3 Heading
	{
		// RVA 0xDA8008
		get
		{
			return _heading;
		}
		// RVA 0xDA8014
		set
		{
			_heading.X = value.X;
			_heading.Y = value.Y;
			_heading.Z = value.Z;
			_isDirty = true;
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
			_siding.X = value.X;
			_siding.Y = value.Y;
			_siding.Z = value.Z;
			_isDirty = true;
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
			return _radius;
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
			if (_isDirty)
			{
				// C2DMatrix setters _11.._33 (RVAs 0xAB69E8..) store at matrix offsets 0x00..0x20 in order
				_localToWorld._11 = _heading.X;
				_localToWorld._12 = -_heading.Z;
				_localToWorld._13 = _position.X;
				_localToWorld._21 = _heading.Z;
				_localToWorld._22 = _heading.X;
				_localToWorld._23 = _position.Z;
				_localToWorld._31 = 0f;
				_localToWorld._32 = 0f;
				_localToWorld._33 = 1.0f;
			}
			return _localToWorld;
		}
	}

	// RVA 0xDA8308
	public override void Init()
	{
		_transform = _actor.GetComponent<TransformComponent>(ComponentType.TransformComponent);
	}

	// RVA 0xDA8310
	public void LookAt(TransformComponent other)
	{
		float hx = _heading.X;
		float hy = _heading.Y;
		float hz = _heading.Z;
		float dx = other._position.X - _position.X;
		float dy = other._position.Y - _position.Y;
		float dz = other._position.Z - _position.Z;
		Vector3 diff = new Vector3(dx, dy, dz);
		// PORT-CHECK: rt_da6824 is Vector3.LengthSquared (verified in the binary, see GroundFissure)
		float lenSq = diff.LengthSquared();
		if (0.001f < lenSq)
		{
			Vector3 n = Vector3.Normalize(diff);
			_heading.X = n.X;
			_heading.Y = n.Y;
			_heading.Z = n.Z;
			_isDirty = true;
			// FP-ORDER: (hz * n.Z) + ((hx * n.X) + (hy * n.Y))
			if (hz * n.Z + (hx * n.X + hy * n.Y) < 0.99f)
			{
				int otherId = other._actor.ActorID;
				_actor.OnActorLookAtTargetEvent(otherId);
			}
		}
	}

	// RVA 0xDA8520
	public void SetRadius(float radius)
	{
		_radius = radius;
	}

	// RVA 0xDA8528
	public TransformComponent()
	{

	}
}
