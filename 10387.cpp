class Solution {
public:
    int integerReplacement(int n) {
        long long x = n;
        int ops = 0;
        while (x > 1) {
            if (x & 1) {
                x += (x == 3 || (x & 3) == 1) ? -1 : 1;
                ++ops;
            }
            int t = __builtin_ctzll(x);
            x >>= t;
            ops += t;
        }
        return ops;
    }
};