class Solution {
    public int countKthRoots(int l, int r, int k) {
        if (k == 1) {
            return r - l + 1;
        }
        return countUpTo(r, k) - countUpTo(l - 1, k);
    }

    private int countUpTo(long n, int k) {
        if (n < 0) {
            return 0;
        }
        int lo = 0;
        int hi = (int) Math.min(n, (long) Math.pow(n, 1.0 / k) + 2);
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            if (powLe(mid, k, n)) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo + 1;
    }

    private boolean powLe(long base, int exp, long limit) {
        long res = 1;
        for (int i = 0; i < exp; i++) {
            if (res > limit / base && base > 0) {
                return false;
            }
            res *= base;
            if (res > limit) {
                return false;
            }
        }
        return res <= limit;
    }
}