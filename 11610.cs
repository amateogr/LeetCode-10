using System;
using System.Collections.Generic;

public class Solution {
    public int VisiblePoints(IList<IList<int>> points, int angle, IList<int> location) {
        int n = points.Count;
        int locX = location[0];
        int locY = location[1];
        int same = 0;
        int count = 0;

        double[] angles = new double[n * 2];

        for (int i = 0; i < n; i++) {
            IList<int> p = points[i];
            int dx = p[0] - locX;
            int dy = p[1] - locY;
            if (dx == 0 && dy == 0) {
                same++;
            } else {
                angles[count++] = Math.Atan2(dy, dx);
            }
        }

        Array.Sort(angles, 0, count);

        const double TwoPi = Math.PI * 2.0;
        for (int i = 0; i < count; i++) {
            angles[count + i] = angles[i] + TwoPi;
        }

        double fov = angle * (Math.PI / 180.0) + 1e-12;
        int maxWindow = 0;
        int left = 0;
        int total = count * 2;

        for (int right = 0; right < total; right++) {
            while (angles[right] - angles[left] > fov) {
                left++;
            }
            int window = right - left + 1;
            if (window > maxWindow) {
                maxWindow = window;
            }
        }

        return maxWindow + same;
    }
}