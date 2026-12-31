public class Solution {
    public double GetProbability(int[] balls) {
        int k = balls.Length;
        int total = 0;
        int maxCount = 0;
        for (int i = 0; i < k; i++) {
            total += balls[i];
            if (balls[i] > maxCount) maxCount = balls[i];
        }
        int n = total >> 1;

        double[,] comb = new double[total + 1, maxCount + 1];
        for (int i = 0; i <= total; i++) {
            comb[i, 0] = 1.0;
            int limit = i < maxCount ? i : maxCount;
            for (int j = 1; j <= limit; j++) {
                comb[i, j] = comb[i - 1, j - 1] + comb[i - 1, j];
            }
        }

        int stride = (k << 1) + 1;
        int offset = k;
        double[] dp = new double[(n + 1) * stride];
        double[] next = new double[(n + 1) * stride];
        dp[offset] = 1.0;

        int maxUsed = 0;
        for (int i = 0; i < k; i++) {
            int c = balls[i];
            Array.Clear(next, 0, next.Length);
            int limitUsed = maxUsed < n ? maxUsed : n;
            for (int used = 0; used <= limitUsed; used++) {
                int baseIdx = used * stride;
                for (int d = -k; d <= k; d++) {
                    double cur = dp[baseIdx + d + offset];
                    if (cur == 0.0) continue;

                    if (used + c <= n) {
                        next[(used + c) * stride + (d + 1) + offset] += cur;
                    }
                    next[baseIdx + (d - 1) + offset] += cur;

                    int maxX = c - 1;
                    int rem = n - used;
                    if (maxX > rem) maxX = rem;
                    for (int x = 1; x <= maxX; x++) {
                        next[(used + x) * stride + d + offset] += cur * comb[c, x];
                    }
                }
            }
            maxUsed += c;
            double[] tmp = dp;
            dp = next;
            next = tmp;
        }

        double valid = dp[n * stride + offset];
        double totalWays = 1.0;
        for (int i = 1; i <= n; i++) {
            totalWays = totalWays * (n + i) / i;
        }
        return valid / totalWays;
    }
}