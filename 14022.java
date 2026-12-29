class Solution {
    public int kthDigit(long k) {
        long idx = k - 1;
        if (idx < 9) {
            return (int) (idx + 1);
        }
        idx -= 9;

        int d = 2;
        long startB = 1;
        long pow10 = 10;

        while (true) {
            long endB = pow10 - 1;
            long blockCount = endB - startB + 1;
            long blockDigits = 10L * d;
            long blocksInGroup = idx / blockDigits;

            if (blocksInGroup < blockCount) {
                long b = startB + blocksInGroup;
                long rem = idx % blockDigits;
                long numIdx = rem / d;
                int digitPos = (int) (rem % d);

                long num = (b & 1L) == 0
                        ? b * 10L + numIdx
                        : b * 10L + 9L - numIdx;

                long divisor = 1;
                for (int i = d - 1 - digitPos; i > 0; i--) {
                    divisor *= 10L;
                }
                return (int) ((num / divisor) % 10L);
            }

            idx -= blockCount * blockDigits;
            d++;
            startB = pow10;
            pow10 *= 10L;
        }
    }
}