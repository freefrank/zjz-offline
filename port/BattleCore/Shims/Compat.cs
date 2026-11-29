// Behaviour of the game's runtime (Unity 2018.4 IL2CPP, Mono/referencesource class library) where
// .NET 10 differs. The battle core must call these instead of the .NET versions so results stay
// bit-identical with the phone.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BattleManager
{
    public static class MonoMath
    {
        // referencesource Math.Max/Min: NaN wins, equal values return the second argument (sign of zero!).
        public static float Max(float a, float b) => a > b ? a : (float.IsNaN(a) ? a : b);
        public static float Min(float a, float b) => a < b ? a : (float.IsNaN(a) ? a : b);
        public static double Max(double a, double b) => a > b ? a : (double.IsNaN(a) ? a : b);
        public static double Min(double a, double b) => a < b ? a : (double.IsNaN(a) ? a : b);
    }

    public static class Compat
    {
        // float.ToString() of the original runtime: "G" = 7 significant digits, invariant decimal point.
        public static string F2S(float f) => f.ToString("G7", CultureInfo.InvariantCulture);
        public static string D2S(double d) => d.ToString("G15", CultureInfo.InvariantCulture);

        // List<T>.Sort as in referencesource (ArraySortHelper introsort). The depth limit uses the
        // backing array length (= Capacity), exactly like the original.
        public static void Sort<T>(List<T> list, Comparison<T> cmp)
        {
            if (list.Count < 2) return;
            var keys = list.ToArray();
            IntroSort(keys, 0, keys.Length - 1, 2 * FloorLog2(list.Capacity), cmp);
            for (int i = 0; i < keys.Length; i++) list[i] = keys[i];
        }

        public static void Sort<T>(List<T> list, IComparer<T> comparer) => Sort(list, (comparer ?? Comparer<T>.Default).Compare);
        public static void Sort<T>(List<T> list) => Sort(list, Comparer<T>.Default.Compare);

        public static void Sort<T>(T[] keys, Comparison<T> cmp)
        {
            if (keys.Length < 2) return;
            IntroSort(keys, 0, keys.Length - 1, 2 * FloorLog2(keys.Length), cmp);
        }

        public static void Sort<T>(T[] keys) => Sort(keys, Comparer<T>.Default.Compare);

        static int FloorLog2(int n)
        {
            int r = 0;
            while (n >= 1) { r++; n /= 2; }
            return r;
        }

        static void IntroSort<T>(T[] keys, int lo, int hi, int depthLimit, Comparison<T> cmp)
        {
            while (hi > lo)
            {
                int size = hi - lo + 1;
                if (size <= 16)
                {
                    if (size == 1) return;
                    if (size == 2) { SwapIfGreater(keys, cmp, lo, hi); return; }
                    if (size == 3)
                    {
                        SwapIfGreater(keys, cmp, lo, hi - 1);
                        SwapIfGreater(keys, cmp, lo, hi);
                        SwapIfGreater(keys, cmp, hi - 1, hi);
                        return;
                    }
                    InsertionSort(keys, lo, hi, cmp);
                    return;
                }
                if (depthLimit == 0) { Heapsort(keys, lo, hi, cmp); return; }
                depthLimit--;
                int p = PickPivotAndPartition(keys, lo, hi, cmp);
                IntroSort(keys, p + 1, hi, depthLimit, cmp);
                hi = p - 1;
            }
        }

        static int PickPivotAndPartition<T>(T[] keys, int lo, int hi, Comparison<T> cmp)
        {
            int middle = lo + ((hi - lo) >> 1);
            SwapIfGreater(keys, cmp, lo, middle);
            SwapIfGreater(keys, cmp, lo, hi);
            SwapIfGreater(keys, cmp, middle, hi);
            T pivot = keys[middle];
            Swap(keys, middle, hi - 1);
            int left = lo, right = hi - 1;
            while (left < right)
            {
                while (cmp(keys[++left], pivot) < 0) { }
                while (cmp(pivot, keys[--right]) < 0) { }
                if (left >= right) break;
                Swap(keys, left, right);
            }
            Swap(keys, left, hi - 1);
            return left;
        }

        static void SwapIfGreater<T>(T[] keys, Comparison<T> cmp, int a, int b)
        {
            if (a != b && cmp(keys[a], keys[b]) > 0) { T k = keys[a]; keys[a] = keys[b]; keys[b] = k; }
        }

        static void Swap<T>(T[] a, int i, int j)
        {
            if (i != j) { T t = a[i]; a[i] = a[j]; a[j] = t; }
        }

        static void Heapsort<T>(T[] keys, int lo, int hi, Comparison<T> cmp)
        {
            int n = hi - lo + 1;
            for (int i = n / 2; i >= 1; i--) DownHeap(keys, i, n, lo, cmp);
            for (int i = n; i > 1; i--)
            {
                Swap(keys, lo, lo + i - 1);
                DownHeap(keys, 1, i - 1, lo, cmp);
            }
        }

        static void DownHeap<T>(T[] keys, int i, int n, int lo, Comparison<T> cmp)
        {
            T d = keys[lo + i - 1];
            while (i <= n / 2)
            {
                int child = 2 * i;
                if (child < n && cmp(keys[lo + child - 1], keys[lo + child]) < 0) child++;
                if (!(cmp(d, keys[lo + child - 1]) < 0)) break;
                keys[lo + i - 1] = keys[lo + child - 1];
                i = child;
            }
            keys[lo + i - 1] = d;
        }

        static void InsertionSort<T>(T[] keys, int lo, int hi, Comparison<T> cmp)
        {
            for (int i = lo; i < hi; i++)
            {
                int j = i;
                T t = keys[i + 1];
                while (j >= lo && cmp(t, keys[j]) < 0) { keys[j + 1] = keys[j]; j--; }
                keys[j + 1] = t;
            }
        }
    }
}
