public class Solution {
    public int NumMagicSquaresInside(int[][] grid) {
        int rows = grid.Length;
        int cols = grid[0].Length;
        if (rows < 3 || cols < 3) {
            return 0;
        }

        int count = 0;

        for (int r = 0; r <= rows - 3; r++) {
            int[] row0 = grid[r];
            int[] row1 = grid[r + 1];
            int[] row2 = grid[r + 2];

            for (int c = 0; c <= cols - 3; c++) {
                if (row1[c + 1] != 5) {
                    continue;
                }

                int a = row0[c], b = row0[c + 1], d = row0[c + 2];
                int e = row1[c], f = row1[c + 1], g = row1[c + 2];
                int h = row2[c], i = row2[c + 1], j = row2[c + 2];

                if (a + j != 10 || d + h != 10) {
                    continue;
                }

                if ((uint)(a - 1) >= 9 || (uint)(b - 1) >= 9 || (uint)(d - 1) >= 9 ||
                    (uint)(e - 1) >= 9 || (uint)(g - 1) >= 9 ||
                    (uint)(h - 1) >= 9 || (uint)(i - 1) >= 9 || (uint)(j - 1) >= 9) {
                    continue;
                }

                int mask = (1 << a) | (1 << b) | (1 << d) |
                           (1 << e) | (1 << f) | (1 << g) |
                           (1 << h) | (1 << i) | (1 << j);

                if (mask != 0x3FE) {
                    continue;
                }

                if (a + b + d == 15 &&
                    e + f + g == 15 &&
                    h + i + j == 15 &&
                    a + e + h == 15 &&
                    b + f + i == 15 &&
                    d + g + j == 15 &&
                    a + f + j == 15 &&
                    d + f + h == 15) {
                    count++;
                }
            }
        }

        return count;
    }
}