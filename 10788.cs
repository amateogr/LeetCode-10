public class Solution {
    public int RotatedDigits(int n) {
        int[] digits = new int[11];
        int len = 0;
        for (int t = n; t > 0; t /= 10) {
            digits[len++] = t % 10;
        }
        for (int i = 0, j = len - 1; i < j; i++, j--) {
            int tmp = digits[i];
            digits[i] = digits[j];
            digits[j] = tmp;
        }

        int[,] memo = new int[11, 2];
        for (int i = 0; i < 11; i++) {
            memo[i, 0] = -1;
            memo[i, 1] = -1;
        }

        int Dfs(int pos, int tight, int started, int changed) {
            if (pos == len) {
                return (started & changed) == 1 ? 1 : 0;
            }
            if (tight == 0 && started == 1 && memo[pos, changed] != -1) {
                return memo[pos, changed];
            }

            int limit = tight == 1 ? digits[pos] : 9;
            int total = 0;

            for (int d = 0; d <= limit; d++) {
                if (d == 3 || d == 4 || d == 7) {
                    continue;
                }
                int nextTight = (tight == 1 && d == limit) ? 1 : 0;
                int nextStarted = (started == 1 || d != 0) ? 1 : 0;
                int nextChanged = changed;
                if (nextStarted == 1 && (d == 2 || d == 5 || d == 6 || d == 9)) {
                    nextChanged = 1;
                }
                total += Dfs(pos + 1, nextTight, nextStarted, nextChanged);
            }

            if (tight == 0 && started == 1) {
                memo[pos, changed] = total;
            }
            return total;
        }

        return Dfs(0, 1, 0, 0);
    }
}
