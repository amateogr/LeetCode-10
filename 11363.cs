public class Solution {
    public string LargestMultipleOfThree(int[] digits) {
        int[] count = new int[10];
        int sum = 0;

        for (int i = 0; i < digits.Length; i++) {
            int d = digits[i];
            count[d]++;
            sum += d;
        }

        int rem = sum % 3;
        if (rem == 1) {
            if (!RemoveOne(count, 1, 4, 7)) {
                RemoveTwo(count, 2, 5, 8);
            }
        } else if (rem == 2) {
            if (!RemoveOne(count, 2, 5, 8)) {
                RemoveTwo(count, 1, 4, 7);
            }
        }

        int total = 0;
        for (int d = 0; d < 10; d++) {
            total += count[d];
        }

        if (total == 0) {
            return string.Empty;
        }
        if (count[0] == total) {
            return "0";
        }

        return string.Create(total, count, static (span, freq) => {
            int idx = 0;
            for (int d = 9; d >= 0; d--) {
                int c = freq[d];
                if (c > 0) {
                    span.Slice(idx, c).Fill((char)('0' + d));
                    idx += c;
                }
            }
        });
    }

    private static bool RemoveOne(int[] count, int d1, int d2, int d3) {
        if (count[d1] > 0) { count[d1]--; return true; }
        if (count[d2] > 0) { count[d2]--; return true; }
        if (count[d3] > 0) { count[d3]--; return true; }
        return false;
    }

    private static void RemoveTwo(int[] count, int d1, int d2, int d3) {
        int needed = 2;
        int[] candidates = { d1, d2, d3 };
        for (int i = 0; i < candidates.Length && needed > 0; i++) {
            int d = candidates[i];
            int take = count[d] < needed ? count[d] : needed;
            count[d] -= take;
            needed -= take;
        }
        if (needed > 0) {
            for (int d = 0; d < 10; d++) {
                count[d] = 0;
            }
        }
    }
}