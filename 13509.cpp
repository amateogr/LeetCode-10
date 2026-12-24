class Solution {
public:
    long long maxProduct(vector<int>& nums, int k, int limit) {
        unordered_map<int, set<long long>> dp[2];
        unordered_map<int, char> rc[2];
        long long L = limit;
        for (int x : nums) {
            if (x == 0) {
                for (auto& e : rc[0]) dp[1][e.first].insert(0LL);
                for (auto& e : rc[1]) dp[0][e.first].insert(0LL);
            } else {
                vector<pair<int, long long>> u1, u0;
                for (auto& e : dp[0])
                    for (long long p : e.second) {
                        long long c = p * x;
                        if (c >= -L && c <= L) u1.emplace_back(e.first + x, c);
                    }
                for (auto& e : dp[1])
                    for (long long p : e.second) {
                        long long c = p * x;
                        if (c >= -L && c <= L) u0.emplace_back(e.first - x, c);
                    }
                for (auto& u : u1) dp[1][u.first].insert(u.second);
                for (auto& u : u0) dp[0][u.first].insert(u.second);
            }
            vector<int> v1, v0;
            for (auto& e : rc[0]) v1.push_back(e.first + x);
            for (auto& e : rc[1]) v0.push_back(e.first - x);
            for (int s : v1) rc[1][s] = 1;
            for (int s : v0) rc[0][s] = 1;
            if (x >= -L && x <= L) dp[1][x].insert((long long)x);
            rc[1][x] = 1;
        }
        long long ans = -1;
        for (int p = 0; p < 2; ++p) {
            auto it = dp[p].find(k);
            if (it != dp[p].end() && !it->second.empty())
                ans = max(ans, *it->second.rbegin());
        }
        return ans;
    }
};