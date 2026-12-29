class Solution {
    public int minDays(int n) {
        int[] dp = new int[n + 1];
        java.util.Arrays.fill(dp, Integer.MAX_VALUE / 2);
        dp[0] = -1;
        for (int k = 1; ; k++) {
            int tri = k * (k + 1) / 2;
            if (tri > n) {
                break;
            }
            int cost = k + 1;
            for (int i = tri; i <= n; i++) {
                int candidate = dp[i - tri] + cost;
                if (candidate < dp[i]) {
                    dp[i] = candidate;
                }
            }
        }
        return dp[n];
    }
}