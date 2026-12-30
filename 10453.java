class Solution {
    public int minMoves(int[] nums) {
        int min = nums[0];
        for (int i = 1; i < nums.length; i++) {
            if (nums[i] < min) {
                min = nums[i];
            }
        }
        long moves = 0;
        for (int num : nums) {
            moves += (long) num - min;
        }
        return (int) moves;
    }
}