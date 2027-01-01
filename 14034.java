class Solution {
    public int minBishopMoves(int[] source, int[] target) {
        int dr = Math.abs(source[0] - target[0]);
        int dc = Math.abs(source[1] - target[1]);
        if (((dr ^ dc) & 1) != 0) {
            return -1;
        }
        return dr == dc ? 1 : 2;
    }
}