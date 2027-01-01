using System.Numerics;

public class Solution {
    public int DistinctPrimeFactors(int[] nums) {
        Span<uint> bits = stackalloc uint[32];
        foreach (int num in nums) {
            int n = num;
            if ((n & 1) == 0) {
                bits[2 >> 5] |= 1u << (2 & 31);
                while ((n & 1) == 0) n >>= 1;
            }
            for (int d = 3; d * d <= n; d += 2) {
                if (n % d == 0) {
                    bits[d >> 5] |= 1u << (d & 31);
                    while (n % d == 0) n /= d;
                }
            }
            if (n > 1) {
                bits[n >> 5] |= 1u << (n & 31);
            }
        }
        int count = 0;
        for (int i = 0; i < 32; i++) {
            count += BitOperations.PopCount(bits[i]);
        }
        return count;
    }
}