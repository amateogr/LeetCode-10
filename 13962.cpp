class Solution {
public:
    long long maxSum(vector<int>& nums, int k) {
        int n = nums.size();
        vector<int> srt = nums;
        sort(srt.begin(), srt.end());
        vector<int> vals = srt;
        vals.erase(unique(vals.begin(), vals.end()), vals.end());
        int V = vals.size();
        vector<int> id(n);
        for (int i = 0; i < n; ++i)
            id[i] = lower_bound(vals.begin(), vals.end(), nums[i]) - vals.begin() + 1;
        vector<int> cw(V + 1), co(V + 1);
        vector<long long> sw(V + 1), so(V + 1);
        auto add = [&](vector<int>& c, vector<long long>& s, int i, int dc, long long ds) {
            for (; i <= V; i += i & -i) { c[i] += dc; s[i] += ds; }
        };
        int hb = 1;
        while ((hb << 1) <= V) hb <<= 1;
        auto walk = [&](vector<int>& c, vector<long long>& s, int j) {
            long long res = 0;
            int pos = 0, acc = 0;
            for (int b = hb; b; b >>= 1) {
                int nxt = pos + b;
                if (nxt <= V && acc + c[nxt] < j) { pos = nxt; acc += c[pos]; res += s[pos]; }
            }
            return res + (long long)(j - acc) * vals[pos];
        };
        long long totalAll = accumulate(nums.begin(), nums.end(), 0LL);
        long long ans = LLONG_MIN;
        vector<int> W, O;
        W.reserve(n);
        O.reserve(n);
        for (int l = 0; l < n; ++l) {
            fill(cw.begin(), cw.end(), 0);
            fill(sw.begin(), sw.end(), 0);
            fill(co.begin(), co.end(), 0);
            fill(so.begin(), so.end(), 0);
            O = srt;
            for (int i = 0; i < n; ++i) add(co, so, id[i], 1, nums[i]);
            long long totalO = totalAll, sumW = 0;
            int cntO = n;
            W.clear();
            for (int r = l; r < n; ++r) {
                int v = nums[r];
                O.erase(lower_bound(O.begin(), O.end(), v));
                add(co, so, id[r], -1, -v);
                totalO -= v;
                --cntO;
                W.insert(upper_bound(W.begin(), W.end(), v), v);
                add(cw, sw, id[r], 1, v);
                sumW += v;
                int L = r - l + 1;
                int tmax = min(min(k, L), cntO);
                int lo = 0, hi = tmax;
                while (lo < hi) {
                    int mid = (lo + hi + 1) >> 1;
                    if ((long long)O[cntO - mid] - W[mid - 1] >= 0) lo = mid;
                    else hi = mid - 1;
                }
                long long cand = sumW + (totalO - walk(co, so, cntO - lo)) - walk(cw, sw, lo);
                if (cand > ans) ans = cand;
            }
        }
        return ans;
    }
};