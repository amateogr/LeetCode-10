class Solution {
    public long gcdSum(int[] nums) {
        int n = nums.length;
        int mx = 0;
        for (int i = 0; i < n; i++) {
            if (nums[i] > mx) {
                mx = nums[i];
            }
            nums[i] = gcd(nums[i], mx);
        }
        java.util.Arrays.sort(nums);
        long sum = 0;
        int l = 0;
        int r = n - 1;
        while (l < r) {
            sum += gcd(nums[l++], nums[r--]);
        }
        return sum;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}