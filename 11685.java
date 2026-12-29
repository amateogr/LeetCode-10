class Solution {
    public int[] getSumAbsoluteDifferences(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        long total = 0;
        for (int num : nums) {
            total += num;
        }
        long left = 0;
        for (int i = 0; i < n; i++) {
            long num = nums[i];
            result[i] = (int) (total - 2 * left + (2L * i - n) * num);
            left += num;
        }
        return result;
    }
}