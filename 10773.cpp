class Solution {
public:
    int slidingPuzzle(vector<vector<int>>& board) {
        static constexpr int pw[6] = {1, 6, 36, 216, 1296, 7776};
        static constexpr auto dist = [] {
            array<unsigned char, 46656> d{};
            const int adj[6][3] = {{1, 3}, {0, 2, 4}, {1, 5}, {0, 4}, {1, 3, 5}, {2, 4}};
            const int deg[6] = {2, 3, 2, 2, 3, 2};
            int qc[720], qz[720], h = 0, t = 0;
            d[7465] = 1;
            qc[t] = 7465;
            qz[t++] = 5;
            while (h < t) {
                int c = qc[h], z = qz[h++];
                for (int k = 0; k < deg[z]; ++k) {
                    int n = adj[z][k];
                    int v = (c / pw[n]) % 6;
                    int nc = c + v * (pw[z] - pw[n]);
                    if (!d[nc]) {
                        d[nc] = d[c] + 1;
                        qc[t] = nc;
                        qz[t++] = n;
                    }
                }
            }
            return d;
        }();
        int code = 0;
        for (int i = 0; i < 6; ++i)
            code += board[i / 3][i % 3] * pw[i];
        return dist[code] - 1;
    }
};