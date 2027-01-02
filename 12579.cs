public class Solution {
    public long ColoredCells(int n) {
        long k = n;
        return 1L + 2L * k * (k - 1L);
    }
}