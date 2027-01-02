public class Solution {
    public long[] ResultArray(int[] nums, int k) {
        long[] ans = new long[k];
        long[] dp = new long[k];
        long[] next = new long[k];
        int n = nums.Length;

        for (int i = 0; i < n; i++) {
            int val = nums[i] % k;
            Array.Clear(next, 0, k);
            next[val]++;

            for (int r = 0; r < k; r++) {
                long c = dp[r];
                if (c != 0) {
                    next[(r * val) % k] += c;
                }
            }

            for (int r = 0; r < k; r++) {
                long c = next[r];
                ans[r] += c;
                dp[r] = c;
            }
        }

        return ans;
    }
}