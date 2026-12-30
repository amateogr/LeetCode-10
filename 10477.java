class Solution {
    public int totalHammingDistance(int[] nums) {
        int n = nums.length;
        int total = 0;
        for (int bit = 0; bit < 30; bit++) {
            int ones = 0;
            int mask = 1 << bit;
            for (int num : nums) {
                if ((num & mask) != 0) {
                    ones++;
                }
            }
            total += ones * (n - ones);
        }
        return total;
    }
}