public class Solution {
    public bool ReorderedPowerOf2(int n) {
        long target = DigitSignature(n);
        for (int i = 0; i < 30; i++) {
            if (DigitSignature(1 << i) == target) {
                return true;
            }
        }
        return false;
    }

    private static long DigitSignature(int x) {
        long sig = 0;
        while (x > 0) {
            int d = x % 10;
            sig += 1L << (d * 4);
            x /= 10;
        }
        return sig;
    }
}