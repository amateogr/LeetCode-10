import java.util.Arrays;
import java.util.concurrent.ThreadLocalRandom;

class Solution {
    private final int[][] rects;
    private final long[] prefix;
    private final long total;

    public Solution(int[][] rects) {
        this.rects = rects;
        int n = rects.length;
        this.prefix = new long[n];
        long sum = 0;
        for (int i = 0; i < n; i++) {
            long width = (long) rects[i][2] - rects[i][0] + 1;
            long height = (long) rects[i][3] - rects[i][1] + 1;
            sum += width * height;
            prefix[i] = sum;
        }
        this.total = sum;
    }

    public int[] pick() {
        long target = ThreadLocalRandom.current().nextLong(total);
        int pos = Arrays.binarySearch(prefix, target);
        int idx = pos >= 0 ? pos + 1 : -(pos + 1);
        long prev = idx == 0 ? 0 : prefix[idx - 1];
        long rem = target - prev;
        int width = rects[idx][2] - rects[idx][0] + 1;
        int x = rects[idx][0] + (int) (rem % width);
        int y = rects[idx][1] + (int) (rem / width);
        return new int[]{x, y};
    }
}