
namespace BattleManager;

public abstract class DataBaseConfig<T0> where T0 : class, new()
{
	protected static T0 _instance;

	public static T0 Instance
	{
		get
		{
			throw null;
		}
	}

	public virtual void Start()
	{
		throw null;
	}

	protected DataBaseConfig()
	{
		throw null;
	}

	protected virtual void Init()
	{
		throw null;
	}

	protected T GetConfig<T>(string path)
	{
		//IL_0002: Expected VT, but got Obj
		throw null;
	}

	private static string Read(string path)
	{
		throw null;
	}
}
