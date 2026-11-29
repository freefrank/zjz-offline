
namespace BattleManager.Matrix2D;

public struct C2DMatrix
{
	private Matrix _matrix;

	public float _11
	{
		// RVA 0xAB69E8
		set
		{
			_matrix._11 = value;
		}
	}

	public float _12
	{
		// RVA 0xAB69F0
		set
		{
			_matrix._12 = value;
		}
	}

	public float _13
	{
		// RVA 0xAB69F8
		set
		{
			_matrix._13 = value;
		}
	}

	public float _21
	{
		// RVA 0xAB6A00
		set
		{
			_matrix._21 = value;
		}
	}

	public float _22
	{
		// RVA 0xAB6A08
		set
		{
			_matrix._22 = value;
		}
	}

	public float _23
	{
		// RVA 0xAB6A10
		set
		{
			_matrix._23 = value;
		}
	}

	public float _31
	{
		// RVA 0xAB6A18
		set
		{
			_matrix._31 = value;
		}
	}

	public float _32
	{
		// RVA 0xAB6A20
		set
		{
			_matrix._32 = value;
		}
	}

	public float _33
	{
		// RVA 0xAB6A28
		set
		{
			_matrix._33 = value;
		}
	}

	public Matrix Matrix
	{
		// RVA 0xAB6A30
		get
		{
			return _matrix;
		}
	}

	// RVA 0xAB6A4C
	public void Rotate(Vector2 fwd)
	{
		// PORT-CHECK: Ghidra labels the first matrix field "_22" (offset 0 of the struct = _11); stack matrix layout read from the pseudo-C: [X,-Y,0, Y,X,0, 0,0,1]
		Matrix rot = default(Matrix);
		rot._11 = fwd.X;
		rot._12 = -fwd.Y;
		rot._13 = 0f;
		rot._21 = fwd.Y;
		rot._22 = fwd.X;
		rot._23 = 0f;
		rot._31 = 0f;
		rot._32 = 0f;
		rot._33 = 1f;
		MatrixMultiplyIn(rot);
	}

	// RVA 0xAB6A8C
	public void Translate(Vector2 point)
	{
		Matrix tr = default(Matrix);
		tr._11 = 1f;
		tr._12 = 0f;
		tr._13 = point.X;
		tr._21 = 0f;
		tr._22 = 1f;
		tr._23 = point.Y;
		tr._31 = 0f;
		tr._32 = 0f;
		tr._33 = 1f;
		MatrixMultiplyIn(tr);
	}

	// RVA 0xAB6AD0
	public void MultiplyMatrix(Matrix inMatrix)
	{
		MatrixMultiplyIn(inMatrix);
	}

	// RVA 0xAB6B0C
	public Vector2 TransformVector2Ds(Vector2 point)
	{
		// FP-ORDER: _13 + ((X*_11) + (Y*_12)) ; _23 + ((X*_21) + (Y*_22))
		Vector2 r;
		r.X = _matrix._13 + (point.X * _matrix._11 + point.Y * _matrix._12);
		r.Y = _matrix._23 + (point.X * _matrix._21 + point.Y * _matrix._22);
		return r;
	}

	// RVA 0xAB6B40
	public Vector2 TransformDir(Vector2 point)
	{
		Vector2 r;
		r.X = point.X * _matrix._11 + point.Y * _matrix._12;
		r.Y = point.X * _matrix._21 + point.Y * _matrix._22;
		return r;
	}

	// @@new C2DMatrix: // RVA 0xD4B214 (unnamed helper called by Rotate/Translate/MultiplyMatrix): _matrix = inMatrix * _matrix (row-major,
	// RVA 0xD4B214 (unnamed helper called by Rotate/Translate/MultiplyMatrix): _matrix = inMatrix * _matrix (row-major,
	// each sum accumulated left to right: (a*b + c*d) + e*f), all 9 results computed before the store
	private void MatrixMultiplyIn(Matrix n)
	{
		float m0 = _matrix._11, m1 = _matrix._12, m2 = _matrix._13;
		float m3 = _matrix._21, m4 = _matrix._22, m5 = _matrix._23;
		float m6 = _matrix._31, m7 = _matrix._32, m8 = _matrix._33;
		float r0 = n._11 * m0 + n._12 * m3 + n._13 * m6;
		float r1 = n._11 * m1 + n._12 * m4 + n._13 * m7;
		float r2 = n._11 * m2 + n._12 * m5 + n._13 * m8;
		float r3 = n._21 * m0 + n._22 * m3 + n._23 * m6;
		float r4 = n._21 * m1 + n._22 * m4 + n._23 * m7;
		float r5 = n._21 * m2 + n._22 * m5 + n._23 * m8;
		float r6 = n._31 * m0 + n._32 * m3 + n._33 * m6;
		float r7 = n._31 * m1 + n._32 * m4 + n._33 * m7;
		float r8 = n._31 * m2 + n._32 * m5 + n._33 * m8;
		_matrix._11 = r0;
		_matrix._12 = r1;
		_matrix._13 = r2;
		_matrix._21 = r3;
		_matrix._22 = r4;
		_matrix._23 = r5;
		_matrix._31 = r6;
		_matrix._32 = r7;
		_matrix._33 = r8;
	}
	// @@end
}
