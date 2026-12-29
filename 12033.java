class Solution {
    public int minOperations(int[][] grid, int x) {
        int[] freq = new int[10001];
        int min = 10001;
        int max = 0;
        int rem = grid[0][0] % x;
        int total = 0;

        for (int[] row : grid) {
            for (int v : row) {
                if (v % x != rem) {
                    return -1;
                }
                freq[v]++;
                if (v < min) min = v;
                if (v > max) max = v;
                total++;
            }
        }

        int half = (total + 1) / 2;
        int count = 0;
        int median = min;
        for (int v = min; v <= max; v++) {
            count += freq[v];
            if (count >= half) {
                median = v;
                break;
            }
        }

        long ops = 0;
        for (int v = min; v <= max; v++) {
            if (freq[v] > 0) {
                ops += (long) Math.abs(v - median) * freq[v];
            }
        }

        return (int) (ops / x);
    }
}