
namespace BattleManager;

public abstract class DataBaseConfig<T0> where T0 : class, new()
{
	protected static T0 _instance;

	public static T0 Instance
	{
		get
		{
			// RVA 0x20925EC: lazily Activator.CreateInstance<T0>()
			if (_instance == null)
			{
				_instance = new T0();
			}
			return _instance;
		}
	}

	public virtual void Start()
	{
		// RVA 0x20926F8: empty
	}

	protected DataBaseConfig()
	{
		// RVA 0x20926FC calls the virtual Init(). In IL the derived field initialisers run before this; the
		// port keeps those in the derived constructors, which therefore call Init() themselves at the end.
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
