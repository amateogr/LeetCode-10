class Solution {
    public int sumOfPrimesInRange(int n) {
        int r = 0;
        for (int x = n; x > 0; x /= 10) {
            r = r * 10 + x % 10;
        }
        int lo = Math.min(n, r);
        int hi = Math.max(n, r);
        if (hi < 2) {
            return 0;
        }
        int sum = 0;
        if (lo <= 2) {
            sum += 2;
        }
        int start = Math.max(3, lo);
        if ((start & 1) == 0) {
            start++;
        }
        for (int i = start; i <= hi; i += 2) {
            if (isPrime(i)) {
                sum += i;
            }
        }
        return sum;
    }

    private boolean isPrime(int x) {
        if (x < 2) {
            return false;
        }
        if (x == 2 || x == 3) {
            return true;
        }
        if (x % 2 == 0 || x % 3 == 0) {
            return false;
        }
        for (int i = 5; (long) i * i <= x; i += 6) {
            if (x % i == 0 || x % (i + 2) == 0) {
                return false;
            }
        }
        return true;
    }
}