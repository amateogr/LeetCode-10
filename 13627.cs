using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class Solution {
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public long MaximumMedianSum(int[] nums) {
        int n = nums.Length;
        int target = n / 3;
        int min = int.MaxValue, max = int.MinValue;

        ref int baseRef = ref MemoryMarshal.GetArrayDataReference(nums);
        for (int i = 0; i < n; i++) {
            int v = Unsafe.Add(ref baseRef, i);
            if (v < min) min = v;
            if (v > max) max = v;
        }

        long range = (long)max - min + 1;
        if (range <= 2_000_000) {
            int r = (int)range;
            int[] freq = new int[r];
            ref int fRef = ref MemoryMarshal.GetArrayDataReference(freq);

            for (int i = 0; i < n; i++) {
                Unsafe.Add(ref fRef, Unsafe.Add(ref baseRef, i) - min)++;
            }

            long sum = 0;
            int skipped = 0;
            bool take = true;

            for (int i = 0; i < r; i++) {
                int c = Unsafe.Add(ref fRef, i);
                if (c == 0) continue;

                if (skipped < target) {
                    int rem = target - skipped;
                    if (c <= rem) {
                        skipped += c;
                        continue;
                    }
                    skipped = target;
                    c -= rem;
                }

                long val = (long)i + min;
                int pairs = c >> 1;
                sum += val * pairs;

                if ((c & 1) != 0) {
                    if (take) sum += val;
                    take = !take;
                }
            }
            return sum;
        }

        Array.Sort(nums);
        long res = 0;
        for (int i = target; i < n - 1; i += 2) {
            res += Unsafe.Add(ref baseRef, i);
        }
        return res;
    }
}