using System.Collections.Generic;

public class Solution {
    public long CountGoodIntegers(int n, int k) {
        int half = (n + 1) / 2;
        int start = 1;
        for (int i = 1; i < half; i++) {
            start *= 10;
        }
        int end = start * 10 - 1;
        bool odd = (n & 1) == 1;

        var seen = new HashSet<ulong>();
        Span<int> freq = stackalloc int[10];

        for (int i = start; i <= end; i++) {
            long pal = i;
            int temp = odd ? i / 10 : i;
            while (temp > 0) {
                pal = pal * 10 + (temp % 10);
                temp /= 10;
            }

            if (pal % k != 0) {
                continue;
            }

            freq.Clear();
            long x = pal;
            while (x > 0) {
                freq[(int)(x % 10)]++;
                x /= 10;
            }

            ulong sig = 0;
            for (int d = 0; d < 10; d++) {
                sig |= (ulong)freq[d] << (d << 2);
            }
            seen.Add(sig);
        }

        long[] fact = new long[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i;
        }

        long ans = 0;
        long totalPerm = fact[n];

        foreach (ulong sig in seen) {
            long denom = 1;
            int zeroCount = 0;
            for (int d = 0; d < 10; d++) {
                int c = (int)((sig >> (d << 2)) & 0xF);
                if (d == 0) {
                    zeroCount = c;
                }
                if (c > 1) {
                    denom *= fact[c];
                }
            }
            ans += (totalPerm / denom) * (n - zeroCount) / n;
        }

        return ans;
    }
}