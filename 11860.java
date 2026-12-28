class Solution {
    public int[] memLeak(int memory1, int memory2) {
        long m1 = memory1;
        long m2 = memory2;
        long d = Math.abs(m1 - m2);
        long k = (long) ((Math.sqrt(1.0 + 8.0 * d) - 1.0) / 2.0);
        while ((k + 1) * (k + 2) / 2 <= d) {
            k++;
        }
        while (k * (k + 1) / 2 > d) {
            k--;
        }
        if (m1 >= m2) {
            m1 -= k * (k + 1) / 2;
        } else {
            m2 -= k * (k + 1) / 2;
        }
        long i = k + 1;
        long a = Math.max(m1, m2);
        long b = Math.min(m1, m2);
        long x = (long) ((-(i - 1) + Math.sqrt((i - 1.0) * (i - 1.0) + 4.0 * a)) / 2.0);
        while ((x + 1) * (i + x) <= a) {
            x++;
        }
        while (x * (i + x - 1) > a) {
            x--;
        }
        long y = (long) ((-i + Math.sqrt((double) i * i + 4.0 * b)) / 2.0);
        while ((y + 1) * (i + y + 1) <= b) {
            y++;
        }
        while (y * (i + y) > b) {
            y--;
        }
        if (x > y + 1) {
            x = y + 1;
        }
        if (y > x) {
            y = x;
        }
        a -= x * (i + x - 1);
        b -= y * (i + y);
        int crashTime = (int) (i + x + y);
        if (m1 >= m2) {
            return new int[]{crashTime, (int) a, (int) b};
        }
        return new int[]{crashTime, (int) b, (int) a};
    }
}