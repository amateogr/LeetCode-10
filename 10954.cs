public class Solution {
    public long MinimumPerimeter(long neededApples) {
        long left = 1;
        long right = 100000;

        while (left < right) {
            long mid = left + (right - left) / 2;
            long apples = 2 * mid * (mid + 1) * (2 * mid + 1);

            if (apples >= neededApples) {
                right = mid;
            } else {
                left = mid + 1;
            }
        }

        return left * 8;
    }
}