public class Solution {
    public int LargestComponentSize(int[] nums) {
        int n = nums.Length;
        if (n == 0) return 0;

        int max = 0;
        for (int i = 0; i < n; i++) {
            if (nums[i] > max) max = nums[i];
        }
        if (max <= 1) return 1;

        int[] spf = new int[max + 1];
        List<int> primes = new List<int>();
        for (int i = 2; i <= max; i++) {
            if (spf[i] == 0) {
                spf[i] = i;
                primes.Add(i);
            }
            int pCount = primes.Count;
            for (int j = 0; j < pCount; j++) {
                int p = primes[j];
                long prod = (long)i * p;
                if (prod > max) break;
                spf[(int)prod] = p;
                if (i % p == 0) break;
            }
        }

        int[] parent = new int[max + 1];
        for (int i = 2; i <= max; i++) parent[i] = i;

        int Find(int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        void Union(int a, int b) {
            int ra = Find(a);
            int rb = Find(b);
            if (ra != rb) parent[rb] = ra;
        }

        for (int i = 0; i < n; i++) {
            int x = nums[i];
            if (x <= 1) continue;
            int first = spf[x];
            int cur = x;
            while (cur > 1) {
                int p = spf[cur];
                Union(first, p);
                do {
                    cur /= p;
                } while (cur % p == 0);
            }
        }

        int[] freq = new int[max + 1];
        int ans = 0;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            if (x <= 1) continue;
            int r = Find(spf[x]);
            int c = ++freq[r];
            if (c > ans) ans = c;
        }

        return ans > 0 ? ans : 1;
    }
}