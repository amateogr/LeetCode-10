using System;

public class Solution {
    public int NumberOfPairs(int[][] points) {
        int n = points.Length;
        Array.Sort(points, static (a, b) => {
            int cmp = a[0].CompareTo(b[0]);
            return cmp != 0 ? cmp : b[1].CompareTo(a[1]);
        });

        int count = 0;
        for (int i = 0; i < n; i++) {
            int y1 = points[i][1];
            int maxY = int.MinValue;
            for (int j = i + 1; j < n; j++) {
                int y2 = points[j][1];
                if (y2 <= y1 && y2 > maxY) {
                    count++;
                    maxY = y2;
                    if (maxY == y1) {
                        break;
                    }
                }
            }
        }

        return count;
    }
}