class Solution {
public:
    vector<int> getFinalState(vector<int>& nums, int k, int multiplier) {
        const long long MOD = 1000000007;
        int n = nums.size();
        if (multiplier == 1) {
            for (int& x : nums) x %= MOD;
            return nums;
        }
        long long mx = *max_element(nums.begin(), nums.end());
        vector<pair<long long, int>> h(n);
        for (int i = 0; i < n; ++i) h[i] = {nums[i], i};
        auto cmp = [](const pair<long long, int>& a, const pair<long long, int>& b) { return a > b; };
        make_heap(h.begin(), h.end(), cmp);
        int sz = n;
        while (k && h[0].first <= mx) {
            pop_heap(h.begin(), h.begin() + sz, cmp);
            h[sz - 1].first *= multiplier;
            push_heap(h.begin(), h.begin() + sz, cmp);
            --k;
        }
        vector<int> ans(n);
        long long p = 1;
        if (k) {
            long long e = k / n, b = multiplier;
            for (; e; e >>= 1) {
                if (e & 1) p = p * b % MOD;
                b = b * b % MOD;
            }
            long long p1 = p * multiplier % MOD;
            for (int r = k % n; r; --r) {
                pop_heap(h.begin(), h.begin() + sz, cmp);
                --sz;
                ans[h[sz].second] = h[sz].first % MOD * p1 % MOD;
            }
        }
        for (int t = 0; t < sz; ++t)
            ans[h[t].second] = h[t].first % MOD * p % MOD;
        return ans;
    }
};