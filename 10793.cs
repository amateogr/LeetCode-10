public class Solution {
    public int PreimageSizeFZF(int k) {
        long lo = 0;
        long hi = 5L * k + 5;
        while (lo <= hi) {
            long mid = lo + ((hi - lo) >> 1);
            long zeros = CountZeroes(mid);
            if (zeros == k) {
                return 5;
            }
            if (zeros < k) {
                lo = mid + 1;
            } else {
                hi = mid - 1;
            }
        }
        return 0;
    }

    private static long CountZeroes(long x) {
        long count = 0;
        while (x > 0) {
            x /= 5;
            count += x;
        }
        return count;
    }
}