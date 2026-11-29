
namespace BattleManager;

public class DYLog
{
	// RVA 0x10ED31C
	public static void Log(string str)
	{
		// logging only: no effect on the simulation
	}

	// RVA 0x10EE110
	public static void Warn(string str)
	{
		// logging only: original writes to Console.Out
	}

	// RVA 0x10EE178
	public static void Error(string str)
	{
		// logging only: original writes to Console.Out
	}

	// RVA 0x10EE1E0
	public DYLog()
	{
		throw null;
	}
}
