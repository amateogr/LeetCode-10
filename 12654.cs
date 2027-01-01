public class Solution {
    public int MinOperations(int[] nums) {
        int n = nums.Length;
        int ones = 0;
        int overallGcd = nums[0];

        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) ones++;
            overallGcd = Gcd(overallGcd, nums[i]);
        }

        if (ones > 0) return n - ones;
        if (overallGcd > 1) return -1;

        int minLen = int.MaxValue;
        for (int i = 0; i < n; i++) {
            int g = nums[i];
            for (int j = i + 1; j < n; j++) {
                g = Gcd(g, nums[j]);
                if (g == 1) {
                    int len = j - i + 1;
                    if (len < minLen) minLen = len;
                    break;
                }
            }
        }

        return minLen == int.MaxValue ? -1 : n + minLen - 2;
    }

    private static int Gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}