public class Solution {
    public int MaxValueAfterReverse(int[] nums) {
        int n = nums.Length;
        int baseValue = 0;
        int minMax = int.MaxValue;
        int maxMin = int.MinValue;

        for (int i = 0; i < n - 1; i++) {
            int a = nums[i];
            int b = nums[i + 1];
            baseValue += Math.Abs(a - b);
            if (a > b) {
                if (a < minMax) minMax = a;
                if (b > maxMin) maxMin = b;
            } else {
                if (b < minMax) minMax = b;
                if (a > maxMin) maxMin = a;
            }
        }

        int extra = (maxMin - minMax) * 2;
        if (extra < 0) extra = 0;

        int first = nums[0];
        int last = nums[n - 1];
        for (int i = 0; i < n - 1; i++) {
            int edge = Math.Abs(nums[i] - nums[i + 1]);
            int prefixGain = Math.Abs(first - nums[i + 1]) - edge;
            int suffixGain = Math.Abs(last - nums[i]) - edge;
            if (prefixGain > extra) extra = prefixGain;
            if (suffixGain > extra) extra = suffixGain;
        }

        return baseValue + extra;
    }
}