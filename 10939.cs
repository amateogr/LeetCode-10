public class Solution {
    public int MinAreaRect(int[][] points) {
        int n = points.Length;
        if (n < 4) return 0;

        var set = new HashSet<long>(n);
        for (int i = 0; i < n; i++) {
            int[] p = points[i];
            set.Add(((long)p[0] << 32) | (uint)p[1]);
        }

        int minArea = int.MaxValue;

        for (int i = 0; i < n; i++) {
            int x1 = points[i][0];
            int y1 = points[i][1];

            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0];
                int y2 = points[j][1];

                if (x1 == x2 || y1 == y2) continue;

                int area = Math.Abs(x2 - x1) * Math.Abs(y2 - y1);
                if (area >= minArea) continue;

                if (set.Contains(((long)x1 << 32) | (uint)y2) &&
                    set.Contains(((long)x2 << 32) | (uint)y1)) {
                    minArea = area;
                }
            }
        }

        return minArea == int.MaxValue ? 0 : minArea;
    }
}