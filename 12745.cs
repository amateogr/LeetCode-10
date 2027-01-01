public class Solution {
    public int LongestString(int x, int y, int z) {
        int pairs = x < y ? x : y;
        int extra = x != y ? 1 : 0;
        return (pairs * 2 + extra + z) * 2;
    }
}