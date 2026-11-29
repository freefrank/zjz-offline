
namespace BattleManager;

public static class Utils
{
	public static T DeepCopy<T>(T obj)
	{
		// original: BinaryFormatter round trip. Newtonsoft keeps float bits ("R" formatting) and gives a fresh object graph.
		if (obj == null)
		{
			return default;
		}
		return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(Newtonsoft.Json.JsonConvert.SerializeObject(obj));
	}
}
