class Solution {
public:
    long long countNoZeroPairs(long long n) {
        int d[19], m = 0;
        for (long long t = n; t; t /= 10) d[m++] = (int)(t % 10);
        long long dp[2][2][2] = {};
        dp[0][0][0] = 1;
        for (int i = m - 1; i >= 0; --i) {
            long long ndp[2][2][2] = {};
            for (int c = 0; c < 2; ++c)
                for (int sa = 0; sa < 2; ++sa)
                    for (int sb = 0; sb < 2; ++sb) {
                        long long v = dp[c][sa][sb];
                        if (!v) continue;
                        for (int ci = 0; ci < 2; ++ci) {
                            int S = d[i] + 10 * c - ci;
                            int lo = S > 9 ? S - 9 : 0;
                            int hi = S < 9 ? S : 9;
                            for (int x = lo; x <= hi; ++x) {
                                int y = S - x;
                                if (sa && x == 0) continue;
                                if (sb && y == 0) continue;
                                ndp[ci][sa | (x != 0)][sb | (y != 0)] += v;
                            }
                        }
                    }
            for (int c = 0; c < 2; ++c)
                for (int sa = 0; sa < 2; ++sa)
                    for (int sb = 0; sb < 2; ++sb)
                        dp[c][sa][sb] = ndp[c][sa][sb];
        }
        return dp[0][1][1];
    }
};