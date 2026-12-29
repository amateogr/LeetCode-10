class Solution {
    public int[] getBiggestThree(int[][] grid) {
        int m = grid.length;
        int n = grid[0].length;
        int[][] d1 = new int[m + 1][n + 1];
        int[][] d2 = new int[m + 1][n + 1];

        for (int r = 0; r < m; r++) {
            int[] row = grid[r];
            int[] d1Prev = d1[r];
            int[] d1Curr = d1[r + 1];
            int[] d2Prev = d2[r];
            int[] d2Curr = d2[r + 1];
            for (int c = 0; c < n; c++) {
                int val = row[c];
                d1Curr[c + 1] = d1Prev[c] + val;
                d2Curr[c] = d2Prev[c + 1] + val;
            }
        }

        int first = -1, second = -1, third = -1;

        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                int v = grid[r][c];
                if (v != first && v != second && v != third) {
                    if (v > first) {
                        third = second;
                        second = first;
                        first = v;
                    } else if (v > second) {
                        third = second;
                        second = v;
                    } else if (v > third) {
                        third = v;
                    }
                }

                int maxK = Math.min(Math.min(r, m - 1 - r), Math.min(c, n - 1 - c));
                for (int k = 1; k <= maxK; k++) {
                    int sum = (d1[r + 1][c + k + 1] - d1[r - k][c])
                            + (d1[r + k + 1][c + 1] - d1[r][c - k])
                            + (d2[r + 1][c - k] - d2[r - k][c + 1])
                            + (d2[r + k + 1][c] - d2[r][c + k + 1])
                            - grid[r - k][c]
                            - grid[r + k][c]
                            - grid[r][c - k]
                            - grid[r][c + k];

                    if (sum != first && sum != second && sum != third) {
                        if (sum > first) {
                            third = second;
                            second = first;
                            first = sum;
                        } else if (sum > second) {
                            third = second;
                            second = sum;
                        } else if (sum > third) {
                            third = sum;
                        }
                    }
                }
            }
        }

        if (second == -1) {
            return new int[] { first };
        }
        if (third == -1) {
            return new int[] { first, second };
        }
        return new int[] { first, second, third };
    }
}