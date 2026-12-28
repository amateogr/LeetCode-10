class Solution {
    public long countDistinct(long n) {
        long pow10 = 1;
        long pow9 = 1;
        int len = 1;
        long ans = 0;

        while (pow10 * 10 <= n) {
            pow10 *= 10;
            pow9 *= 9;
            ans += pow9;
            len++;
        }

        long rem = n;
        for (int i = 0; i < len; i++) {
            int d = (int) (rem / pow10);
            if (d == 0) {
                return ans;
            }
            ans += (long) (d - 1) * pow9;
            rem %= pow10;
            pow10 /= 10;
            pow9 /= 9;
        }

        return ans + 1;
    }
}