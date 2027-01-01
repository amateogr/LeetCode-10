using System.Runtime.InteropServices;

public class Solution {
    public long InterchangeableRectangles(int[][] rectangles) {
        int n = rectangles.Length;
        var counts = new Dictionary<double, int>(n);
        long pairs = 0;

        for (int i = 0; i < n; i++) {
            int[] rect = rectangles[i];
            double ratio = (double)rect[0] / rect[1];
            ref int count = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, ratio, out bool exists);
            if (exists) {
                pairs += count;
                count++;
            } else {
                count = 1;
            }
        }

        return pairs;
    }
}