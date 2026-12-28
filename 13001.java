class Solution {
    public int minMovesToCaptureTheQueen(int a, int b, int c, int d, int e, int f) {
        if (a == e && !(c == a && (d - b) * (d - f) < 0)) {
            return 1;
        }
        if (b == f && !(d == b && (c - a) * (c - e) < 0)) {
            return 1;
        }
        if (Math.abs(c - e) == Math.abs(d - f)) {
            int dc = e > c ? 1 : -1;
            int df = f > d ? 1 : -1;
            for (int x = c + dc, y = d + df; x != e; x += dc, y += df) {
                if (x == a && y == b) {
                    return 2;
                }
            }
            return 1;
        }
        return 2;
    }
}