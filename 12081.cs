public class Solution {
    public long KMirror(int k, int n) {
        long sum = 0;
        int found = 0;
        Span<int> digits = stackalloc int[64];

        for (long baseNum = 1; found < n; baseNum *= 10) {
            long limit = baseNum * 10;

            for (int parity = 0; parity < 2 && found < n; parity++) {
                for (long i = baseNum; i < limit && found < n; i++) {
                    long palindrome = i;
                    long x = parity == 0 ? i / 10 : i;
                    while (x > 0) {
                        palindrome = palindrome * 10 + (x % 10);
                        x /= 10;
                    }

                    if (IsBaseKPalindrome(palindrome, k, digits)) {
                        sum += palindrome;
                        found++;
                    }
                }
            }
        }

        return sum;
    }

    private static bool IsBaseKPalindrome(long value, int k, Span<int> digits) {
        int len = 0;
        while (value > 0) {
            digits[len++] = (int)(value % k);
            value /= k;
        }

        int left = 0;
        int right = len - 1;
        while (left < right) {
            if (digits[left] != digits[right]) {
                return false;
            }
            left++;
            right--;
        }

        return true;
    }
}