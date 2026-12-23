class Solution {
    int m;
    unordered_map<int, int> remap;
    mt19937 rng;
    uniform_int_distribution<int> dist;

public:
    Solution(int n, vector<int>& blacklist)
        : m(n - blacklist.size()), rng(random_device{}()), dist(0, m - 1) {
        unordered_set<int> black(blacklist.begin(), blacklist.end());
        remap.reserve(blacklist.size());
        int w = m;
        for (int b : blacklist) {
            if (b < m) {
                while (black.count(w)) ++w;
                remap[b] = w++;
            }
        }
    }

    int pick() {
        int r = dist(rng);
        auto it = remap.find(r);
        return it == remap.end() ? r : it->second;
    }
};