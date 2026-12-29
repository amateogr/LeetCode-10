class Solution {
    public long zeroFilledSubarray(int[] nums) {
        long count = 0;
        long streak = 0;
        for (int n : nums) {
            if (n == 0) {
                streak++;
                count += streak;
            } else {
                streak = 0;
            }
        }
        return count;
    }
}