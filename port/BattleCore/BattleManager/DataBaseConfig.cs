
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
		// RVA 0x2092750
	}

	protected T GetConfig<T>(string path)
	{
		// RVA 0xE3AC38 (shared by every DataBaseConfig<X>.GetConfig<Dictionary<..>>): Read(path) then Newtonsoft DeserializeObject<T>
		// (the pseudo-C also constructs an unused StringBuilder)
		string json = Read(path);
		return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
	}

	private static string Read(string path)
	{
		// RVA 0x2092754: the original took the last '/' segment and looked it up in GameConfig._configContentCache / the asset bundle
		// (returned null when path had no segments); the port reads it from ConfigSource, which also strips the directory part
		return ConfigSource.Read(path);
	}
}
