public class Solution {
    public int[] NumMovesStones(int a, int b, int c) {
        int x = a, y = b, z = c;
        if (x > y) (x, y) = (y, x);
        if (y > z) (y, z) = (z, y);
        if (x > y) (x, y) = (y, x);

        int max = z - x - 2;
        int min = max == 0 ? 0 : (y - x <= 2 || z - y <= 2 ? 1 : 2);

        return new[] { min, max };
    }
}