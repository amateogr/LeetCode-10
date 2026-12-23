class Solution {
public:
    bool hasSameDigits(const string& s) {
        int m = (int)s.size() - 2;
        if (m == 0) return s[0] == s[1];
        static constexpr int C5[5][5] = {
            {1,0,0,0,0},
            {1,1,0,0,0},
            {1,2,1,0,0},
            {1,3,3,1,0},
            {1,4,1,4,1}
        };
        static constexpr int CRT[2][5] = {
            {0,6,2,8,4},
            {5,1,7,3,9}
        };
        int md[16], id[16] = {}, k = 0;
        for (int t = m; t; t /= 5) md[k++] = t % 5;
        int diff = 0;
        for (int i = 0; i <= m; ++i) {
            int b = 1;
            for (int j = 0; j < k; ++j) {
                b = b * C5[md[j]][id[j]] % 5;
                if (!b) break;
            }
            int c = CRT[(i & m) == i][b];
            diff += c * (s[i] - s[i + 1]);
            for (int j = 0; j < k && ++id[j] == 5; ++j) id[j] = 0;
        }
        return diff % 10 == 0;
    }
};