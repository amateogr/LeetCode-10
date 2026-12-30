public class Solution {
    public int NthMagicalNumber(int n, int a, int b) {
        const long Mod = 1_000_000_007;
        long la = a, lb = b;
        long lcm = la / Gcd(la, lb) * lb;
        long low = la < lb ? la : lb;
        long high = low * n;
        while (low < high) {
            long mid = low + ((high - low) >> 1);
            if (mid / la + mid / lb - mid / lcm < n) {
                low = mid + 1;
            } else {
                high = mid;
            }
        }
        return (int)(low % Mod);
    }

    private static long Gcd(long x, long y) {
        while (y != 0) {
            long t = x % y;
            x = y;
            y = t;
        }
        return x;
    }
}