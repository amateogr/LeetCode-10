class Solution {
    long long solve(const vector<int>& nums, int k, int start) {
        const long long NEG = -(1LL << 60);

        vector<long long> dp((2 * k + 1) * 3, NEG);
        dp[start] = 0;

        for (int x : nums) {
            for (int p = 2 * k - 1; p >= 0; --p) {
                int base = p * 3;

                for (int b = 0; b < 3; ++b) {
                    long long cur = dp[base + b];

                    if (cur == NEG) continue;

                    if (b < 2) {
                        int next = base + 4 + b;
                        dp[next] = max(dp[next], cur + x);
                    }

                    if (b > 0) {
                        int next = base + 2 + b;
                        dp[next] = max(dp[next], cur - x);
                    }
                }
            }
        }

        long long ans = 0;

        for (int p = 0; p <= 2 * k; p += 2) {
            ans = max(ans, dp[p * 3 + start]);
        }

        return ans;
    }

public:
    long long maximumScore(vector<int>& nums, int k) {
        return max({
            solve(nums, k, 0),
            solve(nums, k, 1),
            solve(nums, k, 2)
        });
    }
};