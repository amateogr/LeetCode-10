class Solution {
    public long minimumMaxValue(int n, int index, int value) {
        if (value == 1) {
            return -1;
        }
        long p = value;
        if ((value & 1) == 0) {
            p = 2;
        } else {
            for (long d = 3; d * d <= value; d += 2) {
                if (value % d == 0) {
                    p = d;
                    break;
                }
            }
        }
        if ((long) value - p - ((long) index - 1) * 2L <= 0) {
            return -1;
        }
        if (index == n - 1) {
            return value;
        }
        return (long) value + p + ((long) n - 2 - index) * 2L;
    }
}