class Solution {
public:
    string crackSafe(int n, int k) {
        int total = 1;
        for (int i = 0; i < n; ++i) total *= k;
        string s;
        s.reserve(total + n - 1);
        int a[5] = {};
        auto db = [&](auto&& self, int t, int p) -> void {
            if (t > n) {
                if (n % p == 0)
                    for (int i = 1; i <= p; ++i) s.push_back('0' + a[i]);
                return;
            }
            a[t] = a[t - p];
            self(self, t + 1, p);
            for (int j = a[t - p] + 1; j < k; ++j) {
                a[t] = j;
                self(self, t + 1, t);
            }
        };
        db(db, 1, 1);
        for (int i = 0; i < n - 1; ++i) s.push_back(s[i]);
        return s;
    }
};