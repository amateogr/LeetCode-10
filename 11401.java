class Solution {
    public boolean checkOverlap(int radius, int xCenter, int yCenter, int x1, int y1, int x2, int y2) {
        long dx = xCenter - (xCenter < x1 ? x1 : (xCenter > x2 ? x2 : xCenter));
        long dy = yCenter - (yCenter < y1 ? y1 : (yCenter > y2 ? y2 : yCenter));
        long r = radius;
        return dx * dx + dy * dy <= r * r;
    }
}