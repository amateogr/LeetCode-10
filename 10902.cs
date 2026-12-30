public class Solution {
    public int AtMostNGivenDigitSet(string[] digits, int n) {
        Span<char> buf = stackalloc char[16];
        n.TryFormat(buf, out int len);
        ReadOnlySpan<char> s = buf.Slice(0, len);

        int k = digits.Length;
        int total = 0;

        if (k == 1) {
            total += len - 1;
        } else {
            int pow = k;
            for (int l = 1; l < len; l++) {
                total += pow;
                pow *= k;
            }
        }

        for (int i = 0; i < len; i++) {
            char c = s[i];
            int less = 0;
            bool equal = false;

            for (int j = 0; j < k; j++) {
                char d = digits[j][0];
                if (d < c) {
                    less++;
                } else if (d == c) {
                    equal = true;
                    break;
                } else {
                    break;
                }
            }

            if (less > 0) {
                int rem = len - 1 - i;
                int p = 1;
                for (int r = 0; r < rem; r++) {
                    p *= k;
                }
                total += less * p;
            }

            if (!equal) {
                return total;
            }
        }

        return total + 1;
    }
}