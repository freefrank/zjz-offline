// Leaf-function check: same inputs as Offline/Oracle's leaf probe on the phone, compare float bits.
using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using BattleManager;

static class Leaf
{
    static string F(float f) => f.ToString("G9", CultureInfo.InvariantCulture);

    public static int Run(string path)
    {
        var doc = JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        int bad = 0, n = 0;
        var r = new BattleManager.Random();
        r.Init(1212218593);
        int i = 0;
        foreach (var e in doc.GetProperty("rand").EnumerateArray())
        {
            i++;
            string mine = i % 3 == 0 ? r.Range(0, 100).ToString() : F(r.Range(-3.5f, 7.25f));
            string want = e.GetString();
            if (!Same(mine, want)) { if (bad++ < 5) Console.WriteLine($"rand #{i}: pc {mine} phone {want}"); }
            n++;
        }
        foreach (var e in doc.GetProperty("vec").EnumerateArray())
        {
            var parts = e.GetString().Split('|');
            var inp = Array.ConvertAll(parts[0].Split(','), s => float.Parse(s, CultureInfo.InvariantCulture));
            var a = new BattleManager.Vector3 { X = inp[0], Y = inp[1], Z = inp[2] };
            var c = new BattleManager.Vector3 { X = inp[3], Y = inp[4], Z = inp[5] };
            var nv = BattleManager.Vector3.Normalize(a);
            string mine = $"{F(nv.X)},{F(nv.Y)},{F(nv.Z)}|{F(BattleManager.Vector3.Distance(a, c))}|{F(BattleManager.Vector3.Dot(a, c))}";
            string want = parts[1] + "|" + parts[2] + "|" + parts[3];
            if (!SameList(mine, want)) { if (bad++ < 10) Console.WriteLine($"vec {parts[0]}: pc {mine} phone {want}"); }
            n++;
        }
        Console.WriteLine($"leaf: {n - bad}/{n} identical");
        return bad == 0 ? 0 : 1;
    }

    static bool Same(string a, string b)
    {
        if (a == b) return true;
        return float.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
            && float.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
            && BitConverter.SingleToInt32Bits(x) == BitConverter.SingleToInt32Bits(y);
    }

    static bool SameList(string a, string b)
    {
        var pa = a.Split(new[] { ',', '|' });
        var pb = b.Split(new[] { ',', '|' });
        if (pa.Length != pb.Length) return false;
        for (int i = 0; i < pa.Length; i++) if (!Same(pa[i], pb[i])) return false;
        return true;
    }
}
