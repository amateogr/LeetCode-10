public class Solution {
    public int FindSmallestInteger(int[] nums, int value) {
        int[] counts = new int[value];
        int n = nums.Length;

        for (int i = 0; i < n; i++) {
            int rem = nums[i] % value;
            if (rem < 0) {
                rem += value;
            }
            counts[rem]++;
        }

        int mex = 0;
        while (true) {
            int rem = mex % value;
            if (counts[rem] == 0) {
                return mex;
            }
            counts[rem]--;
            mex++;
        }
    }
}