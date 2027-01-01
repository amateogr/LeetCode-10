public class Solution {
    public int MaximumSwap(int num) {
        Span<int> digits = stackalloc int[10];
        int n = 0;
        int temp = num;
        while (temp > 0) {
            digits[n++] = temp % 10;
            temp /= 10;
        }
        if (n <= 1) return num;

        Span<int> last = stackalloc int[10];
        last.Fill(-1);
        for (int i = 0; i < n; i++) {
            int d = digits[i];
            if (last[d] == -1) {
                last[d] = i;
            }
        }

        for (int i = n - 1; i >= 0; i--) {
            int d = digits[i];
            for (int candidate = 9; candidate > d; candidate--) {
                int j = last[candidate];
                if (j != -1 && j < i) {
                    int t = digits[i];
                    digits[i] = digits[j];
                    digits[j] = t;
                    int result = 0;
                    for (int k = n - 1; k >= 0; k--) {
                        result = result * 10 + digits[k];
                    }
                    return result;
                }
            }
        }

        return num;
    }
}