public class Solution {
    public long SmallestNumber(long num) {
        if (num == 0) {
            return 0;
        }

        bool negative = num < 0;
        long n = negative ? -num : num;

        Span<int> freq = stackalloc int[10];
        while (n > 0) {
            freq[(int)(n % 10)]++;
            n /= 10;
        }

        long result = 0;

        if (negative) {
            for (int d = 9; d >= 0; d--) {
                while (freq[d]-- > 0) {
                    result = result * 10 + d;
                }
            }
            return -result;
        }

        for (int d = 1; d <= 9; d++) {
            if (freq[d] > 0) {
                result = d;
                freq[d]--;
                break;
            }
        }

        for (int d = 0; d <= 9; d++) {
            while (freq[d]-- > 0) {
                result = result * 10 + d;
            }
        }

        return result;
    }
}