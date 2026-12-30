public class Solution {
    public int NumMusicPlaylists(int n, int goal, int k) {
        const long Mod = 1_000_000_007;
        long[] dp = new long[n + 1];
        dp[0] = 1;

        for (int i = 1; i <= goal; i++) {
            for (int j = n; j >= 1; j--) {
                long replay = j > k ? dp[j] * (j - k) % Mod : 0;
                long fresh = dp[j - 1] * (n - j + 1) % Mod;
                dp[j] = (replay + fresh) % Mod;
            }
            dp[0] = 0;
        }

        return (int)dp[n];
    }
}