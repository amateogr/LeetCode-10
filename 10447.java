import java.util.Arrays;

class Solution {
    public int numberOfBoomerangs(int[][] points) {
        int n = points.length;
        int total = 0;
        int[] dists = new int[n];
        for (int i = 0; i < n; i++) {
            int xi = points[i][0];
            int yi = points[i][1];
            int idx = 0;
            for (int j = 0; j < n; j++) {
                if (i == j) {
                    continue;
                }
                int dx = xi - points[j][0];
                int dy = yi - points[j][1];
                dists[idx++] = dx * dx + dy * dy;
            }
            Arrays.sort(dists, 0, idx);
            int count = 1;
            for (int k = 1; k < idx; k++) {
                if (dists[k] == dists[k - 1]) {
                    count++;
                } else {
                    total += count * (count - 1);
                    count = 1;
                }
            }
            total += count * (count - 1);
        }
        return total;
    }
}