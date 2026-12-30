public class Solution {
    public int MaxBuilding(int n, int[][] restrictions) {
        int m = restrictions.Length;
        if (m == 0) {
            return n - 1;
        }

        Array.Sort(restrictions, static (a, b) => a[0] - b[0]);

        int len = m + 2;
        int[] ids = new int[len];
        long[] heights = new long[len];

        ids[0] = 1;
        heights[0] = 0;

        for (int i = 0; i < m; i++) {
            ids[i + 1] = restrictions[i][0];
            heights[i + 1] = restrictions[i][1];
        }

        ids[len - 1] = n;
        heights[len - 1] = n - 1;

        for (int i = 1; i < len; i++) {
            long candidate = heights[i - 1] + (ids[i] - ids[i - 1]);
            if (candidate < heights[i]) {
                heights[i] = candidate;
            }
        }

        for (int i = len - 2; i >= 0; i--) {
            long candidate = heights[i + 1] + (ids[i + 1] - ids[i]);
            if (candidate < heights[i]) {
                heights[i] = candidate;
            }
        }

        long ans = 0;
        for (int i = 1; i < len; i++) {
            long h1 = heights[i - 1];
            long h2 = heights[i];
            long dist = ids[i] - ids[i - 1];
            long peak = (h1 + h2 + dist) >> 1;
            if (peak > ans) {
                ans = peak;
            }
        }

        return (int)ans;
    }
}