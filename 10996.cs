using System;

public class Solution {
    public int NumSquarefulPerms(int[] nums) {
        int n = nums.Length;
        if (n == 1) {
            return 1;
        }

        int[] adj = new int[n];
        for (int i = 0; i < n; i++) {
            int mask = 0;
            long a = nums[i];
            for (int j = 0; j < n; j++) {
                if (i == j) {
                    continue;
                }
                long sum = a + nums[j];
                long root = (long)Math.Sqrt(sum);
                if (root * root == sum) {
                    mask |= 1 << j;
                }
            }
            adj[i] = mask;
        }

        int size = 1 << n;
        int[] dp = new int[size * n];
        for (int i = 0; i < n; i++) {
            dp[(1 << i) * n + i] = 1;
        }

        for (int mask = 1; mask < size; mask++) {
            for (int last = 0; last < n; last++) {
                int ways = dp[mask * n + last];
                if (ways == 0) {
                    continue;
                }
                int candidates = adj[last] & ~mask;
                while (candidates != 0) {
                    int lsb = candidates & -candidates;
                    int next = BitOperations.TrailingZeroCount((uint)lsb);
                    dp[(mask | lsb) * n + next] += ways;
                    candidates ^= lsb;
                }
            }
        }

        long total = 0;
        int fullOffset = (size - 1) * n;
        for (int last = 0; last < n; last++) {
            total += dp[fullOffset + last];
        }

        Array.Sort(nums);
        int count = 1;
        for (int i = 1; i <= n; i++) {
            if (i < n && nums[i] == nums[i - 1]) {
                count++;
            } else {
                for (int k = 2; k <= count; k++) {
                    total /= k;
                }
                count = 1;
            }
        }

        return (int)total;
    }
}