# Porting the battle core (IL2CPP → C#)

The goal is a C# battle core whose simulation is **bit-identical** to the phone, so it can replace the
original for headless training, mods with new mechanics, and (via NativeAOT + LuaJIT ffi) the game itself.

## Layout

| Path | What |
|---|---|
| `port/BattleCore/` | the library. One file per type, generated from the IL2CPP metadata (`tools/port/make_skeleton.py`). Every member carries `// RVA 0x...`. Bodies start as `throw null;`. |
| `port/BattleCore/Shims/Compat.cs` | runtime behaviour of the original that .NET 10 does differently (sort, Math.Max/Min, float formatting). |
| `port/BattleCli/` | harness: `leaf` (math probes), `replay` (whole battles against the phone's oracle), `match` / `batch` (rule-bot matches, see `port/BattleBot`). |
| `port/BattleBot/` | C# port of the Lua rule bot (`Offline/Bot.lua`) and the headless match driver (`Offline/Sim.lua` `Sim.Match`). Hand-written, not generated. |
| `port/work/batches.json` | translation batches (`tools/port/batches.py`). |
| `port/work/out/*.cs.txt` | translated bodies, merged into the skeleton by `tools/port/merge.py`. |
| `data/re/clean/*.c` | Ghidra pseudo-C with IL2CPP noise removed (`tools/re/decompile.py`, `tools/re/clean_c.py`). Not in git. |
| `data/re/vtables.json` | vtable slot → method name per class. |
| `C:/Users/freefrank/tools/zjz-oracle/*.json` (large, outside the repo) | phone oracle: users, inputs, every event, per-frame RNG + actor state (`Offline/Oracle.lua`). |

## Snippet format (what translators write)

```
//@@ 0xBFC738
<statements of the member whose skeleton line is `// RVA 0xBFC738`, without the outer braces>
//@@ SIG BattleManager/Actor.cs | public T GetComponent<T>()
<statements for a member that has no RVA comment (generic methods); text after | = its declaration line>
//@@ NEW BattleManager/Battle.cs | Battle
<new member declarations inside type Battle: static constructor, private helpers, ...>
```

`python tools/port/merge.py` applies all snippet files; re-running is safe (later snippets win).

## Translation rules

Determinism first, readability second. The port must compute exactly what the phone computes.

1. **Signatures and names are fixed** by the skeleton. Do not rename, re-type or remove members. You may add
   private helpers with `NEW`. Use the C# signature, not Ghidra's (struct methods often show `this` in the
   wrong parameter).
2. **Float arithmetic:** keep `float` as `float` and `double` as `double`, with the same conversions the
   pseudo-C shows. Never simplify, reorder or merge float expressions. No `MathF.FusedMultiplyAdd`.
   - Ghidra drops parentheses in chains of `+` and `*`: `a + b + c` in the C text may be `a + (b + c)`.
     When the function ends with a `/* FP-ORDER ... */` block, **use the grouping shown there** (leaves like
     `vector1@8` are byte offsets into a struct: 0 = X, 4 = Y, 8 = Z).
   - `SQRT(x)` on a float → `MathF.Sqrt(x)`. `ABS` → `MathF.Abs` / `Math.Abs`. Calls into libm
     (`plt_sin`, `plt_cos`, `plt_pow`, `plt_atan2f`, ...) → the `System.Math`/`MathF` function of the same
     precision.
   - `NAN(x)` checks followed by `halt_baddata()` or a second `plt_sqrtf` call are the compiler's errno path
     for sqrt; ignore them.
3. **`Math.Max/Min` on float/double → `MonoMath.Max/Min`** (NaN and signed-zero rules differ in .NET 10).
   Integer Max/Min may use `Math.Max/Min`.
4. **Sorting:** `List<T>.Sort(...)` / `Array.Sort(...)` → `Compat.Sort(list, comparison)`. Never LINQ
   `OrderBy` unless the original used LINQ.
5. **float/double → string:** `Compat.F2S(f)` / `Compat.D2S(d)`; ints with `.ToString()`.
6. **Collections:** same .NET types (`List`, `Dictionary`, `HashSet`, `Queue`), same iteration order, same
   insert/remove order. Inlined `List.Add` (writes to `_items`, `_size`, `_version`) is just `list.Add(x)`.
   Shared generic code shows odd type names (`List<lfAniSpeed>`, `Dictionary<Material,Material>`); the
   `_MI_Method_...` argument names the real instantiation, and the skeleton field type is authoritative.
7. **Virtual calls** look like `(*(x->klass->vtable)._5_Update.methodPtr)(x, ...)` → `x.Update(...)`.
   `_N_unknown` slots: look the slot up in `data/re/vtables.json` under the receiver's static type.
   Interface calls go through `il2cpp_interface_method(obj, IFoo_TypeInfo, slot)`.
8. **Runtime helpers** (already renamed in the pseudo-C): `il2cpp_object_new(T_TypeInfo)` + `T___ctor(...)`
   → `new T(...)`; `il2cpp_box` → boxing; `il2cpp_raise(ex)` → `throw`; array creation
   (`il2cpp_array_new`-like calls with a TypeInfo and a length) → `new T[n]`.
   `STR("...")` is a string literal. Hex constants stay as written (`0x54` may be an enum value: cast to the
   enum type the skeleton uses).
9. **Null checks** were removed from the pseudo-C because C# throws the same exceptions. Keep explicit
   `if (x == null)` tests that are real logic. Ghidra sometimes still prints the null path of a just-created
   object as a full copy of the code (`if (list == null) { calls on (T *)0x0 ... }`) before the real path; translate
   the second copy (the `AIPlayer` constructor's `_aiBuildingID` had 55 ids on the null path, 56 on the real one).
10. **Closures and iterators:** compiler-generated classes (`_003C_003Ec__DisplayClass1_0`, `<X>b__0`
    methods) exist in the skeleton. Port them literally: create the closure object, set its fields,
    make the delegate from its method. Same for `<>c` static lambda holders. Iterator classes were
    dropped from the skeleton; write those methods with `yield return`.
11. **Static constructors** (`.cctor` in the pseudo-C, no skeleton slot): add `static T() { ... }` with `NEW`.
12. **Events:** the skeleton has `event` declarations with backing fields `m_XEvent`; raise them as the
    pseudo-C does (`X?.Invoke(...)` on the backing delegate). Adding/removing handlers: `+=` / `-=`.
13. **Config loading:** `DataBaseConfig<T>.Read(path)` reads a JSON text; route it through
    `ConfigSource.Read(path)` (`Shims`), which the harness points at `data/re/config/`.
14. Do not port code that only serves the Unity client or the network (`MsgFormat` encode/decode,
    ZipHelper, file IO, DYLog bodies may become no-ops that return nothing).
15. When something cannot be determined, write the best reading and put `// PORT-CHECK: <why>` above it.

## Verifying

```
dotnet build port/BattleCore
dotnet run --project port/BattleCli -c Release -- leaf C:/Users/freefrank/tools/zjz-oracle/leaf.json
dotnet run --project port/BattleCli -c Release -- replay C:/Users/freefrank/tools/zjz-oracle/<id>.json
bash tools/port/rebuild.sh replay <oracle.json>   # regenerate + merge + build + compare
```

`replay` runs the recorded inputs and compares RNG state, every actor's position and HP per frame, and every
event against the phone, and prints the first divergence.

## In the game (port/BattleNative)

The APK runs battles on `libzjzbattle.so`: BattleCore compiled with NativeAOT for `linux-bionic-arm64`, C ABI in
`port/BattleNative/Exports.cs`, driven by `mods/offline/lua/Offline/Port.lua` through LuaJIT ffi.

```
bash tools/port/build_native.sh android      # Docker; -> port/BattleNative/out/android/libzjzbattle.so (goes into the APK)
bash tools/port/native_test.sh <oracle dir>  # linux-x64 build + the oracles through the same C ABI (ctypes)
```

Things to keep in mind when changing BattleCore:
- NativeAOT trims what it can't see. New collection types used by config or `Utils.DeepCopy` data need
  `dotnet run port/BattleNative/gen/GenRoots.cs` (regenerates `Roots.g.cs`). The symptom is
  `Unable to find default constructor for System.Collections.Generic.List...` from Newtonsoft.
- A new input (a new player action) goes into `Inputs.Apply` with the JSON shape `Offline/Recorder.lua` writes,
  so recording, replay and the bots share it.
- On a dev build, push the `.so` to `/sdcard/Android/data/com.dygame.fight/files/native/` and restart the game;
  `Port.shadow = true` runs the original IL2CPP battle next to it and reports the first differing event.
  `OfflineServer.PortCheck.Run({ids})` does the same headless for recorded battles.
