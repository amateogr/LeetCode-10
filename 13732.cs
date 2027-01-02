public class Solution {
    public long MaxProduct(int[] nums) {
        int max1 = int.MinValue, max2 = int.MinValue, max3 = int.MinValue;
        int min1 = int.MaxValue, min2 = int.MaxValue;

        for (int i = 0; i < nums.Length; i++) {
            int x = nums[i];

            if (x >= max1) {
                max3 = max2;
                max2 = max1;
                max1 = x;
            } else if (x >= max2) {
                max3 = max2;
                max2 = x;
            } else if (x > max3) {
                max3 = x;
            }

            if (x <= min1) {
                min2 = min1;
                min1 = x;
            } else if (x < min2) {
                min2 = x;
            }
        }

        long p1 = (long)max1 * max2;
        long p2 = (long)min1 * min2;
        long p3 = (long)max1 * min1;

        long maxAbsPair = Math.Max(Math.Abs(p1), Math.Max(Math.Abs(p2), Math.Abs(p3)));
        long replacedMax = 100000L * maxAbsPair;

        long origMax = Math.Max((long)max1 * max2 * max3, (long)max1 * min1 * min2);

        return Math.Max(replacedMax, origMax);
    }
}