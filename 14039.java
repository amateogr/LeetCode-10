class Solution {
    private static final long MOD = 1_000_000_007L;

    public int sumDecoded(long[] nums) {
        long total = 0L;
        for (int i = 0; i < nums.length; i++) {
            long val = nums[i];
            int width = (int) (val % 10L);
            long d = val / 10L;

            long pow10 = 10L;
            int digits = 1;
            while (pow10 <= d) {
                pow10 *= 10L;
                digits++;
            }

            int rem = digits - width;
            long div = 1L;
            for (int j = 0; j < rem; j++) {
                div *= 10L;
            }

            long x = d / div;
            long y = d % div;

            total += modPow(x, y, MOD);
            if (total >= MOD) {
                total %= MOD;
            }
        }
        return (int) (total % MOD);
    }

    private long modPow(long base, long exp, long mod) {
        base %= mod;
        long result = 1L;
        while (exp > 0L) {
            if ((exp & 1L) != 0L) {
                result = (result * base) % mod;
            }
            base = (base * base) % mod;
            exp >>= 1;
        }
        return result;
    }
}