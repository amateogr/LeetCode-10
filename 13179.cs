public class Solution {
    public int ValueAfterKSeconds(int n, int k) {
        const long Mod = 1_000_000_007;
        int r = n - 1 < k ? n - 1 : k;
        long result = 1;
        int total = n + k - 1;

        for (int i = 1; i <= r; i++) {
            result = result * (total - i + 1) % Mod * ModPow(i, Mod - 2, Mod) % Mod;
        }

        return (int)result;
    }

    private static long ModPow(long baseVal, long exp, long mod) {
        long result = 1;
        baseVal %= mod;

        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * baseVal % mod;
            }
            baseVal = baseVal * baseVal % mod;
            exp >>= 1;
        }

        return result;
    }
}