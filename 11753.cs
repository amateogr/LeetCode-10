public class Solution {
    public int MaximumScore(int a, int b, int c) {
        int total = a + b + c;
        int max = Math.Max(a, Math.Max(b, c));
        return Math.Min(total - max, total / 2);
    }
}