public class Solution {
    public bool UniformArray(int[] nums1) {
        int minVal = int.MaxValue;
        int oddCount = 0;

        for (int i = 0; i < nums1.Length; i++) {
            int x = nums1[i];
            if (x < minVal) {
                minVal = x;
            }
            if ((x & 1) != 0) {
                oddCount++;
            }
        }

        return oddCount == 0 || (minVal & 1) != 0;
    }
}