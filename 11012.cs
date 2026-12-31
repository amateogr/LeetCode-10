public class Solution {
    public int NumDupDigitsAtMostN(int n) {
        Span<int> digits = stackalloc int[10];
        int k = 0;
        for (int x = n; x > 0; x /= 10) {
            digits[k++] = x % 10;
        }

        int unique = 0;
        for (int len = 1; len < k; len++) {
            unique += 9 * Perm(9, len - 1);
        }

        int usedMask = 0;
        bool allDistinct = true;
        for (int i = 0; i < k; i++) {
            int d = digits[k - 1 - i];
            int start = i == 0 ? 1 : 0;
            for (int c = start; c < d; c++) {
                if ((usedMask & (1 << c)) == 0) {
                    unique += Perm(9 - i, k - 1 - i);
                }
            }
            if ((usedMask & (1 << d)) != 0) {
                allDistinct = false;
                break;
            }
            usedMask |= 1 << d;
        }

        if (allDistinct) {
            unique++;
        }

        return n - unique;
    }

    private static int Perm(int n, int r) {
        int res = 1;
        for (int i = 0; i < r; i++) {
            res *= n - i;
        }
        return res;
    }
}