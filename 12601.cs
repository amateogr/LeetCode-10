public class Solution {
    public bool PrimeSubOperation(int[] nums) {
        int max = 0;
        for (int i = 0; i < nums.Length; i++) {
            if (nums[i] > max) {
                max = nums[i];
            }
        }

        bool[] isPrime = new bool[max + 1];
        for (int i = 2; i <= max; i++) {
            isPrime[i] = true;
        }
        for (int i = 2; i * i <= max; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j <= max; j += i) {
                    isPrime[j] = false;
                }
            }
        }

        int[] prevPrime = new int[max + 1];
        int lastPrime = 0;
        for (int i = 1; i <= max; i++) {
            prevPrime[i] = lastPrime;
            if (isPrime[i]) {
                lastPrime = i;
            }
        }

        int prev = 0;
        for (int i = 0; i < nums.Length; i++) {
            int limit = nums[i] - prev;
            if (limit <= 0) {
                return false;
            }
            int p = prevPrime[limit];
            prev = nums[i] - p;
        }

        return true;
    }
}