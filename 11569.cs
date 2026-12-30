public class Solution {
    private const int Mod = 1_000_000_007;

    public int NumOfWays(int[] nums) {
        int n = nums.Length;
        if (n <= 2) {
            return 0;
        }

        int stride = n + 1;
        int[] comb = new int[stride * stride];
        for (int i = 0; i <= n; i++) {
            int row = i * stride;
            int prev = (i - 1) * stride;
            comb[row] = 1;
            comb[row + i] = 1;
            for (int j = 1; j < i; j++) {
                int val = comb[prev + j - 1] + comb[prev + j];
                comb[row + j] = val >= Mod ? val - Mod : val;
            }
        }

        int[] buf = new int[n];
        long total = Dfs(nums, 0, n, buf, comb, stride);
        return (int)((total + Mod - 1) % Mod);
    }

    private static long Dfs(int[] nums, int start, int len, int[] buf, int[] comb, int stride) {
        if (len <= 2) {
            return 1;
        }

        int root = nums[start];
        int leftCount = 0;
        int rightCount = 0;

        for (int i = start + 1; i < start + len; i++) {
            int v = nums[i];
            if (v < root) {
                buf[start + leftCount++] = v;
            } else {
                buf[start + len - 1 - rightCount++] = v;
            }
        }

        for (int i = 0; i < leftCount; i++) {
            nums[start + i] = buf[start + i];
        }
        for (int i = 0; i < rightCount; i++) {
            nums[start + leftCount + i] = buf[start + len - 1 - i];
        }

        long leftWays = leftCount <= 2 ? 1 : Dfs(nums, start, leftCount, buf, comb, stride);
        long rightWays = rightCount <= 2 ? 1 : Dfs(nums, start + leftCount, rightCount, buf, comb, stride);

        long ways = comb[(leftCount + rightCount) * stride + leftCount];
        ways = (ways * leftWays) % Mod;
        ways = (ways * rightWays) % Mod;
        return ways;
    }
}