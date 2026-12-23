class Solution {
public:
    long long appealSum(const string& s) {
        long long ans = 0;
        int n = s.size(), last[26] = {};
        for (int i = 0; i < n; ++i) {
            int c = s[i] - 'a';
            ans += (long long)(i + 1 - last[c]) * (n - i);
            last[c] = i + 1;
        }
        return ans;
    }
};