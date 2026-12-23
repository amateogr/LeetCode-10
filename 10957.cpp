class Solution {
public:
    int findJudge(int n, vector<vector<int>>& trust) {
        if ((int)trust.size() < n - 1) return -1;
        vector<short> score(n + 1, 0);
        for (const auto& t : trust) {
            --score[t[0]];
            ++score[t[1]];
        }
        for (int i = 1; i <= n; ++i)
            if (score[i] == n - 1) return i;
        return -1;
    }
};