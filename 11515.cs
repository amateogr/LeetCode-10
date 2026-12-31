public class Solution {
    public double GetMinDistSum(int[][] positions) {
        int n = positions.Length;
        if (n == 1) return 0.0;

        double x = 0.0, y = 0.0;
        for (int i = 0; i < n; i++) {
            x += positions[i][0];
            y += positions[i][1];
        }
        x /= n;
        y /= n;

        const double eps = 1e-8;
        for (int iter = 0; iter < 1000; iter++) {
            double numX = 0.0, numY = 0.0, denom = 0.0;
            bool exactHit = false;

            for (int i = 0; i < n; i++) {
                double dx = x - positions[i][0];
                double dy = y - positions[i][1];
                double dist = Math.Sqrt(dx * dx + dy * dy);
                if (dist < 1e-12) {
                    exactHit = true;
                    continue;
                }
                double w = 1.0 / dist;
                numX += positions[i][0] * w;
                numY += positions[i][1] * w;
                denom += w;
            }

            if (denom == 0.0) return 0.0;

            double nextX = numX / denom;
            double nextY = numY / denom;

            if (!exactHit && Math.Abs(nextX - x) < eps && Math.Abs(nextY - y) < eps) {
                x = nextX;
                y = nextY;
                break;
            }

            x = nextX;
            y = nextY;
        }

        double total = 0.0;
        for (int i = 0; i < n; i++) {
            double dx = x - positions[i][0];
            double dy = y - positions[i][1];
            total += Math.Sqrt(dx * dx + dy * dy);
        }
        return total;
    }
}