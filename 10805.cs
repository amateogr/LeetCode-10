public class Solution {
    public bool SplitArraySameAverage(int[] nums) {
        int n = nums.Length;
        if (n == 1) {
            return false;
        }

        int total = 0;
        for (int i = 0; i < n; i++) {
            total += nums[i];
        }

        int half = n >> 1;
        bool possible = false;
        for (int k = 1; k <= half; k++) {
            if ((total * k) % n == 0) {
                possible = true;
                break;
            }
        }
        if (!possible) {
            return false;
        }

        uint[] dp = new uint[total + 1];
        dp[0] = 1u;
        int currentMax = 0;

        for (int i = 0; i < n; i++) {
            int num = nums[i];
            currentMax += num;
            for (int s = currentMax; s >= num; s--) {
                dp[s] |= dp[s - num] << 1;
            }
        }

        for (int k = 1; k <= half; k++) {
            if ((total * k) % n == 0) {
                int target = (total * k) / n;
                if (((dp[target] >> k) & 1u) != 0) {
                    return true;
                }
            }
        }

        return false;
    }
}