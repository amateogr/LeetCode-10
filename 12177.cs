public class Solution {
    public long[] SumOfThree(long num) {
        if (num % 3 != 0) {
            return Array.Empty<long>();
        }

        long mid = num / 3;
        return new long[] { mid - 1, mid, mid + 1 };
    }
}