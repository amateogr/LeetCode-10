public class Solution {
    public int SubsequencePairCount(int[] nums) {
        const int Mod = 1_000_000_007;
        int maxVal = 0;
        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] > maxVal) maxVal = nums[i];
        }

        int stride = maxVal + 1;
        int[] gcd = new int[stride * stride];
        for (int a = 0; a <= maxVal; a++) {
            gcd[a] = a;
            gcd[a * stride] = a;
        }
        for (int a = 1; a <= maxVal; a++) {
            int row = a * stride;
            for (int b = 1; b <= maxVal; b++) {
                gcd[row + b] = a == b ? a : (a > b ? gcd[(a - b) * stride + b] : gcd[a * stride + (b - a)]);
            }
        }

        int total = stride * stride;
        int[] dp = new int[total];
        dp[0] = 1;

        for (int idx = 0; idx < nums.Length; idx++) {
            int x = nums[idx];
            int[] next = new int[total];
            Array.Copy(dp, next, total);

            for (int g1 = 0; g1 <= maxVal; g1++) {
                int ng1 = gcd[g1 * stride + x];
                int g1Row = g1 * stride;
                int ng1Row = ng1 * stride;

                for (int g2 = 0; g2 <= maxVal; g2++) {
                    int ways = dp[g1Row + g2];
                    if (ways == 0) continue;

                    int idx1 = ng1Row + g2;
                    int sum1 = next[idx1] + ways;
                    next[idx1] = sum1 >= Mod ? sum1 - Mod : sum1;

                    int ng2 = gcd[g2 * stride + x];
                    int idx2 = g1Row + ng2;
                    int sum2 = next[idx2] + ways;
                    next[idx2] = sum2 >= Mod ? sum2 - Mod : sum2;
                }
            }
            dp = next;
        }

        long ans = 0;
        for (int g = 1; g <= maxVal; g++) {
            ans += dp[g * stride + g];
        }
        return (int)(ans % Mod);
    }
}
