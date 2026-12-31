public class Solution {
    public int MinOperations(int[] nums, int[] numsDivide) {
        int g = numsDivide[0];
        for (int i = 1; i < numsDivide.Length && g > 1; i++) {
            g = Gcd(g, numsDivide[i]);
        }

        int target = int.MaxValue;
        for (int i = 0; i < nums.Length; i++) {
            int val = nums[i];
            if (val < target && g % val == 0) {
                target = val;
            }
        }

        if (target == int.MaxValue) {
            return -1;
        }

        int deletions = 0;
        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] < target) {
                deletions++;
            }
        }

        return deletions;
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