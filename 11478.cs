using System;

public class Solution {
    public int MinDistance(int[] houses, int k) {
        int n = houses.Length;
        if (k >= n) return 0;
        Array.Sort(houses);
        int[,] cost = new int[n, n];
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                cost[i, j] = cost[i, j - 1] + houses[j] - houses[(i + j) >> 1];
            }
        }
        int[] dp = new int[n];
        for (int i = 0; i < n; i++) {
            dp[i] = cost[0, i];
        }
        for (int m = 2; m <= k; m++) {
            for (int i = n - 1; i >= m - 1; i--) {
                int best = int.MaxValue;
                for (int j = m - 2; j < i; j++) {
                    int cur = dp[j] + cost[j + 1, i];
                    if (cur < best) best = cur;
                }
                dp[i] = best;
            }
        }
        return dp[n - 1];
    }
}