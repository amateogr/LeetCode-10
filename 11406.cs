public class Solution {
    public string StoneGameIII(int[] stoneValue) {
        int n = stoneValue.Length;
        int dp0 = 0;
        int dp1 = 0;
        int dp2 = 0;

        for (int i = n - 1; i >= 0; i--) {
            int best = int.MinValue;
            int sum = 0;

            for (int k = 0; k < 3 && i + k < n; k++) {
                sum += stoneValue[i + k];
                int next = k == 0 ? dp0 : (k == 1 ? dp1 : dp2);
                int diff = sum - next;
                if (diff > best) {
                    best = diff;
                }
            }

            dp2 = dp1;
            dp1 = dp0;
            dp0 = best;
        }

        if (dp0 > 0) return "Alice";
        if (dp0 < 0) return "Bob";
        return "Tie";
    }
}