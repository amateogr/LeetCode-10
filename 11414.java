class Solution {
    public int findMinFibonacciNumbers(int k) {
        int count = 0;
        while (k > 0) {
            int prev = 0;
            int curr = 1;
            while (curr <= k - prev) {
                int next = prev + curr;
                prev = curr;
                curr = next;
            }
            k -= curr;
            count++;
        }
        return count;
    }
}