public class Solution {
    public long GetDescentPeriods(int[] prices) {
        long total = 1;
        long streak = 1;
        int n = prices.Length;

        for (int i = 1; i < n; i++) {
            streak = (prices[i - 1] - prices[i] == 1) ? streak + 1 : 1;
            total += streak;
        }

        return total;
    }
}