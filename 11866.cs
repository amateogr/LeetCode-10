public class Solution {
    public int RearrangeSticks(int n, int k) {
        const int Mod = 1_000_000_007;
        int[] dp = new int[k + 1];
        dp[1] = 1;

        for (int i = 2; i <= n; i++) {
            int maxJ = i < k ? i : k;
            for (int j = maxJ; j >= 2; j--) {
                dp[j] = (int)((dp[j - 1] + (long)(i - 1) * dp[j]) % Mod);
            }
            dp[1] = (int)((long)(i - 1) * dp[1] % Mod);
        }

        return dp[k];
    }
}