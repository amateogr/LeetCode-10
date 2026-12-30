public class Solution {
    private const long Mod = 1_000_000_007;

    public int ZigZagArrays(int n, int l, int r) {
        int m = r - l + 1;
        if (n == 1) {
            return m % (int)Mod;
        }
        if (m == 1) {
            return 0;
        }
        if (n == 2) {
            return (int)((long)m * (m - 1) % Mod);
        }

        long[] baseMat = new long[m * m];
        for (int i = 0; i < m; i++) {
            int threshold = m - 1 - i;
            int row = i * m;
            for (int k = threshold + 1; k < m; k++) {
                baseMat[row + k] = 1;
            }
        }

        long[] resMat = new long[m * m];
        for (int i = 0; i < m; i++) {
            resMat[i * m + i] = 1;
        }

        long[] scratch = new long[m * m];
        int exp = n - 2;
        while (exp > 0) {
            if ((exp & 1) != 0) {
                Multiply(resMat, baseMat, scratch, m);
                long[] tmp = resMat;
                resMat = scratch;
                scratch = tmp;
            }
            if (exp > 1) {
                Multiply(baseMat, baseMat, scratch, m);
                long[] tmp = baseMat;
                baseMat = scratch;
                scratch = tmp;
            }
            exp >>= 1;
        }

        long sumU = 0;
        for (int i = 0; i < m; i++) {
            long acc = 0;
            int row = i * m;
            for (int j = 0; j < m; j++) {
                acc += resMat[row + j] * j;
                if (acc >= Mod * Mod) {
                    acc %= Mod;
                }
            }
            sumU += acc % Mod;
            if (sumU >= Mod) {
                sumU -= Mod;
            }
        }

        return (int)((sumU * 2) % Mod);
    }

    private static void Multiply(long[] a, long[] b, long[] c, int m) {
        Array.Clear(c, 0, c.Length);
        for (int i = 0; i < m; i++) {
            int rowA = i * m;
            int rowC = i * m;
            for (int k = 0; k < m; k++) {
                long aik = a[rowA + k];
                if (aik == 0) {
                    continue;
                }
                int rowB = k * m;
                for (int j = 0; j < m; j++) {
                    long val = c[rowC + j] + aik * b[rowB + j];
                    if (val >= Mod) {
                        val %= Mod;
                    }
                    c[rowC + j] = val;
                }
            }
        }
    }
}