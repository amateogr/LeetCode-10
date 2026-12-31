public class Solution {
    public double[] GetCollisionTimes(int[][] cars) {
        int n = cars.Length;
        double[] ans = new double[n];
        int[] stack = new int[n];
        int top = 0;

        for (int i = n - 1; i >= 0; i--) {
            int[] carI = cars[i];
            int posI = carI[0];
            int speedI = carI[1];
            double collisionTime = -1.0;

            while (top > 0) {
                int j = stack[top - 1];
                int[] carJ = cars[j];
                int speedJ = carJ[1];

                if (speedI <= speedJ) {
                    top--;
                    continue;
                }

                double t = (double)(carJ[0] - posI) / (speedI - speedJ);
                if (ans[j] < 0.0 || t <= ans[j]) {
                    collisionTime = t;
                    break;
                }

                top--;
            }

            ans[i] = collisionTime;
            stack[top++] = i;
        }

        return ans;
    }
}