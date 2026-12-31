using System.Numerics;

public class Solution {
    private const long Mod = 1_000_000_007L;

    public int MagicalSum(int m, int k, int[] nums) {
        int n = nums.Length;
        long[] fact = new long[m + 1];
        long[] invFact = new long[m + 1];
        fact[0] = 1;
        for (int i = 1; i <= m; i++) {
            fact[i] = fact[i - 1] * i % Mod;
        }
        invFact[m] = ModPow(fact[m], Mod - 2);
        for (int i = m; i >= 1; i--) {
            invFact[i - 1] = invFact[i] * i % Mod;
        }

        int carryStride = k + 1;
        int remStride = (m + 1) * carryStride;
        int totalSize = (m + 1) * remStride;

        long[] dp = new long[totalSize];
        long[] next = new long[totalSize];
        dp[m * remStride + 0 * carryStride + 0] = 1;

        long[] powMod = new long[m + 1];
        long[] weight = new long[m + 1];

        for (int i = 0; i < n; i++) {
            Array.Clear(next);
            long baseVal = nums[i] % Mod;
            powMod[0] = 1;
            weight[0] = invFact[0];
            for (int c = 1; c <= m; c++) {
                powMod[c] = powMod[c - 1] * baseVal % Mod;
                weight[c] = powMod[c] * invFact[c] % Mod;
            }

            for (int rem = 0; rem <= m; rem++) {
                int remOffset = rem * remStride;
                for (int carry = 0; carry <= m; carry++) {
                    int carryOffset = remOffset + carry * carryStride;
                    for (int bits = 0; bits <= k; bits++) {
                        long cur = dp[carryOffset + bits];
                        if (cur == 0) {
                            continue;
                        }

                        for (int c = 0; c <= rem; c++) {
                            int sum = carry + c;
                            int newBits = bits + (sum & 1);
                            if (newBits > k) {
                                continue;
                            }
                            int newRem = rem - c;
                            int newCarry = sum >> 1;
                            int dstIdx = newRem * remStride + newCarry * carryStride + newBits;
                            long add = cur * weight[c] % Mod;
                            long updated = next[dstIdx] + add;
                            next[dstIdx] = updated >= Mod ? updated - Mod : updated;
                        }
                    }
                }
            }

            (dp, next) = (next, dp);
        }

        long ans = 0;
        for (int carry = 0; carry <= m; carry++) {
            int pop = BitOperations.PopCount((uint)carry);
            if (pop > k) {
                continue;
            }
            int neededBits = k - pop;
            long val = dp[carry * carryStride + neededBits];
            if (val != 0) {
                ans = (ans + val * fact[m]) % Mod;
            }
        }

        return (int)ans;
    }

    private static long ModPow(long x, long exp) {
        long res = 1;
        x %= Mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                res = res * x % Mod;
            }
            x = x * x % Mod;
            exp >>= 1;
        }
        return res;
    }
}