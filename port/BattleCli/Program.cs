using System;

static class Program
{
    static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("usage: BattleCli leaf <leaf.json> | replay <oracle.json> [...]");
            return 2;
        }
        switch (args[0])
        {
            case "leaf": return Leaf.Run(args[1]);
            default: Console.WriteLine("unknown command " + args[0]); return 2;
        }
    }
}
