public class Solution {
    public long MinOperations(int[] nums, int x, int k) {
        int n = nums.Length;
        int winCount = n - x + 1;
        long[] cost = new long[winCount];

        var low = new PriorityQueue<int, int>();
        var high = new PriorityQueue<int, int>();
        var delayed = new Dictionary<int, int>(x * 2);

        long sumLow = 0, sumHigh = 0;
        int lowSize = 0, highSize = 0;

        void PruneLow() {
            while (low.Count > 0) {
                int val = low.Peek();
                if (delayed.TryGetValue(val, out int cnt) && cnt > 0) {
                    delayed[val] = cnt - 1;
                    low.Dequeue();
                } else {
                    break;
                }
            }
        }

        void PruneHigh() {
            while (high.Count > 0) {
                int val = high.Peek();
                if (delayed.TryGetValue(val, out int cnt) && cnt > 0) {
                    delayed[val] = cnt - 1;
                    high.Dequeue();
                } else {
                    break;
                }
            }
        }

        void Balance() {
            int targetLow = (x + 1) >> 1;
            while (lowSize > targetLow) {
                PruneLow();
                int val = low.Dequeue();
                lowSize--;
                sumLow -= val;
                high.Enqueue(val, val);
                highSize++;
                sumHigh += val;
            }
            while (lowSize < targetLow && highSize > 0) {
                PruneHigh();
                int val = high.Dequeue();
                highSize--;
                sumHigh -= val;
                low.Enqueue(val, -val);
                lowSize++;
                sumLow += val;
            }
            PruneLow();
            PruneHigh();
        }

        for (int i = 0; i < n; i++) {
            int v = nums[i];
            if (lowSize == 0 || v <= low.Peek()) {
                low.Enqueue(v, -v);
                lowSize++;
                sumLow += v;
            } else {
                high.Enqueue(v, v);
                highSize++;
                sumHigh += v;
            }

            if (i >= x) {
                int outVal = nums[i - x];
                delayed[outVal] = delayed.TryGetValue(outVal, out int c) ? c + 1 : 1;
                if (lowSize > 0 && outVal <= low.Peek()) {
                    lowSize--;
                    sumLow -= outVal;
                    if (outVal == low.Peek()) PruneLow();
                } else {
                    highSize--;
                    sumHigh -= outVal;
                    if (highSize > 0 && outVal == high.Peek()) PruneHigh();
                }
            }

            Balance();

            if (i >= x - 1) {
                long med = low.Peek();
                cost[i - x + 1] = (med * lowSize - sumLow) + (sumHigh - med * highSize);
            }
        }

        const long INF = long.MaxValue / 4;
        long[] dp = new long[k + 1];
        Array.Fill(dp, INF);
        dp[0] = 0;

        long[] prev = new long[k + 1];
        long[] best = new long[k + 1];
        Array.Fill(best, INF);
        best[0] = 0;

        long[] prefixMin = new long[winCount];
        long[] dpPrev = new long[k + 1];

        for (int i = 0; i < winCount; i++) {
            if (i >= x) {
                int idx = i - x;
                long c = cost[idx];
                for (int j = k; j >= 1; j--) {
                    if (dp[j - 1] != INF) {
                        long cand = dp[j - 1] + c;
                        if (cand < best[j]) best[j] = cand;
                    }
                }
            }
        }

        Array.Fill(dp, INF);
        dp[0] = 0;
        long[][] layer = new long[k + 1][];
        for (int j = 0; j <= k; j++) {
            layer[j] = new long[winCount];
            Array.Fill(layer[j], INF);
        }

        for (int i = 0; i < winCount; i++) {
            layer[1][i] = cost[i];
        }

        for (int j = 2; j <= k; j++) {
            long minPrev = INF;
            int limit = winCount - (j - 1) * x;
            for (int i = (j - 1) * x; i < winCount; i++) {
                int prevIdx = i - x;
                if (prevIdx >= (j - 2) * x && layer[j - 1][prevIdx] < minPrev) {
                    minPrev = layer[j - 1][prevIdx];
                }
                if (minPrev != INF) {
                    layer[j][i] = minPrev + cost[i];
                }
            }
        }

        long ans = INF;
        for (int i = (k - 1) * x; i < winCount; i++) {
            if (layer[k][i] < ans) ans = layer[k][i];
        }
        return ans;
    }
}