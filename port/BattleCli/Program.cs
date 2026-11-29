using System;

static class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("usage: BattleCli leaf <leaf.json> | replay <oracle.json> [...] | bench <oracle.json> [n] | timers <oracle.json> <from> <to> | mv <oracle.json> <actor> <from> <to>");
            return 2;
        }
        switch (args[0])
        {
            case "leaf": return Leaf.Run(args[1]);
            case "mv": return Debug.Mv(args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]));
            case "timers": return Debug.Timers(args[1], int.Parse(args[2]), int.Parse(args[3]));
            case "bench": return Bench.Run(args[1], args.Length > 2 ? int.Parse(args[2]) : 5);
            case "replay":
                int rc = 0;
                for (int i = 1; i < args.Length; i++) rc |= Replay.Run(args[i]);
                return rc;
            default: Console.WriteLine("unknown command " + args[0]); return 2;
        }
    }
}
