
class Solution {
    private static final long MOD = 1_000_000_007L;

    public int divisibleGame(int[] nums) {
        int n = nums.length;
        int maxVal = 0;
        int minVal = Integer.MAX_VALUE;
        for (int x : nums) {
            if (x > maxVal) maxVal = x;
            if (x < minVal) minVal = x;
        }

        boolean[] hasDivisor = new boolean[maxVal + 1];
        boolean[] present = new boolean[maxVal + 1];
        for (int x : nums) {
            present[x] = true;
        }

        for (int d = 2; d <= maxVal; d++) {
            for (int m = d; m <= maxVal; m += d) {
                if (present[m]) {
                    hasDivisor[d] = true;
                    break;
                }
            }
        }

        long bestDiff = -(long) minVal;
        int bestK = 2;

        for (int k = 2; k <= maxVal; k++) {
            if (!hasDivisor[k]) continue;
            long cur = nums[0] % k == 0 ? nums[0] : -nums[0];
            long best = cur;
            for (int i = 1; i < n; i++) {
                int x = nums[i];
                long gain = x % k == 0 ? x : -x;
                cur = Math.max(gain, cur + gain);
                if (cur > best) best = cur;
            }
            if (best > bestDiff) {
                bestDiff = best;
                bestK = k;
            }
        }

        long ans = ((bestDiff % MOD) * bestK) % MOD;
        if (ans < 0) ans += MOD;
        return (int) ans;
    }
}