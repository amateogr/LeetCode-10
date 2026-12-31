using System;

public class Solution {
    public int NumPoints(int[][] darts, int r) {
        int n = darts.Length;
        if (n <= 1) {
            return n;
        }

        double rad = r;
        double rSq = rad * rad;
        double fourRSq = 4.0 * rSq;
        double eps = 1e-7;
        double rSqEps = rSq + eps;
        double fourRSqEps = fourRSq + eps;

        int ans = 1;

        for (int i = 0; i < n; i++) {
            int[] pi = darts[i];
            double xi = pi[0];
            double yi = pi[1];

            for (int j = i + 1; j < n; j++) {
                int[] pj = darts[j];
                double xj = pj[0];
                double yj = pj[1];

                double dx = xj - xi;
                double dy = yj - yi;
                double distSq = dx * dx + dy * dy;

                if (distSq > fourRSqEps) {
                    continue;
                }

                double mx = (xi + xj) * 0.5;
                double my = (yi + yj) * 0.5;
                double hSq = rSq - distSq * 0.25;
                double h = hSq > 0.0 ? Math.Sqrt(hSq) : 0.0;

                double invDist = distSq > 1e-14 ? 1.0 / Math.Sqrt(distSq) : 0.0;
                double ux = -dy * invDist * h;
                double uy = dx * invDist * h;

                double c1x = mx + ux;
                double c1y = my + uy;
                double c2x = mx - ux;
                double c2y = my - uy;

                int c1 = 0;
                int c2 = 0;

                for (int k = 0; k < n; k++) {
                    int rem = n - k;
                    if (c1 + rem <= ans && c2 + rem <= ans) {
                        break;
                    }

                    int[] pk = darts[k];
                    double px = pk[0];
                    double py = pk[1];

                    double d1x = px - c1x;
                    double d1y = py - c1y;
                    if (d1x * d1x + d1y * d1y <= rSqEps) {
                        c1++;
                    }

                    double d2x = px - c2x;
                    double d2y = py - c2y;
                    if (d2x * d2x + d2y * d2y <= rSqEps) {
                        c2++;
                    }
                }

                int best = c1 > c2 ? c1 : c2;
                if (best > ans) {
                    ans = best;
                }
            }
        }

        return ans;
    }
}