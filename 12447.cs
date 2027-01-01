public class Solution {
    public int SubarrayGCD(int[] nums, int k) {
        int n = nums.Length;
        int count = 0;

        for (int i = 0; i < n; i++) {
            int currentGcd = 0;
            for (int j = i; j < n; j++) {
                int a = currentGcd;
                int b = nums[j];
                while (b != 0) {
                    int t = a % b;
                    a = b;
                    b = t;
                }
                currentGcd = a;

                if (currentGcd < k) {
                    break;
                }
                if (currentGcd == k) {
                    count++;
                }
            }
        }

        return count;
    }
}