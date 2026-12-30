public class Solution {
    public int SumSubseqWidths(int[] nums) {
        Array.Sort(nums);
        const long Mod = 1_000_000_007;
        int n = nums.Length;
        long ans = 0;
        long pow2 = 1;

        for (int i = 0; i < n; i++) {
            ans = (ans + (nums[i] - nums[n - 1 - i]) * pow2) % Mod;
            pow2 = (pow2 << 1) % Mod;
        }

        if (ans < 0) {
            ans += Mod;
        }

        return (int)ans;
    }
}