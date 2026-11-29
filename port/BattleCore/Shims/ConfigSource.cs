// Where config JSON comes from. The original DataBaseConfig<T>.Read(path) took the last path segment
// ("../../common_modules/configs/Unit.json" -> "Unit.json") and returned the text the client had
// loaded (config.unity3d or the mod-patched cache). The port asks this class instead.
using System;
using System.Collections.Generic;
using System.IO;

namespace BattleManager
{
    public static class ConfigSource
    {
        /// Directory with Unit.json, SkillCfg.json, ... (data/re/config in the repo).
        public static string Directory;

        /// Overrides by file name (mods, tests). Checked before Directory.
        public static readonly Dictionary<string, string> Texts = new Dictionary<string, string>();

        /// Custom reader (e.g. the game passing its own cache through ffi). Checked first.
        public static Func<string, string> Reader;

        public static string Read(string path)
        {
            if (path == null) return null;
            string name = path;
            int i = name.LastIndexOf('/');
            if (i >= 0) name = name.Substring(i + 1);
            if (Reader != null)
            {
                string r = Reader(name);
                if (r != null) return r;
            }
            if (Texts.TryGetValue(name, out var t)) return t;
            if (Directory != null)
            {
                string p = Path.Combine(Directory, name);
                if (File.Exists(p)) return File.ReadAllText(p);
            }
            return null;
        }
    }
}
