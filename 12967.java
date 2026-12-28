import java.util.Arrays;

class Solution {
    public long minimumCost(int[] nums) {
        Arrays.sort(nums);
        int n = nums.length;
        int median = nums[n / 2];

        int down = median;
        while (!isPalindrome(down)) {
            down--;
        }

        int up = median;
        while (!isPalindrome(up)) {
            up++;
        }

        return Math.min(cost(nums, down), cost(nums, up));
    }

    private boolean isPalindrome(int x) {
        int original = x;
        int reversed = 0;
        while (x > 0) {
            reversed = reversed * 10 + x % 10;
            x /= 10;
        }
        return reversed == original;
    }

    private long cost(int[] nums, int target) {
        long total = 0;
        for (int num : nums) {
            total += Math.abs((long) num - target);
        }
        return total;
    }
}