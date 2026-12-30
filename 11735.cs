public class Solution {
    private const int Mod = 1_000_000_007;
    private const int MaxK = 10_000;
    private const int MaxE = 13;
    private const int MaxFact = MaxK + MaxE;

    public int[] WaysToFillArray(int[][] queries) {
        int[] spf = new int[MaxK + 1];
        for (int i = 2; i <= MaxK; i++) {
            if (spf[i] == 0) {
                for (int j = i; j <= MaxK; j += i) {
                    if (spf[j] == 0) {
                        spf[j] = i;
                    }
                }
            }
        }

        int[] fact = new int[MaxFact + 1];
        fact[0] = 1;
        for (int i = 1; i <= MaxFact; i++) {
            fact[i] = (int)((long)fact[i - 1] * i % Mod);
        }

        int[] invFact = new int[MaxE + 1];
        invFact[0] = 1;
        int[] inv = new int[MaxE + 1];
        inv[1] = 1;
        for (int i = 2; i <= MaxE; i++) {
            inv[i] = (int)(Mod - (long)(Mod / i) * inv[Mod % i] % Mod);
        }
        for (int i = 1; i <= MaxE; i++) {
            invFact[i] = (int)((long)invFact[i - 1] * inv[i] % Mod);
        }

        int qLen = queries.Length;
        int[] ans = new int[qLen];

        for (int i = 0; i < qLen; i++) {
            int n = queries[i][0];
            int k = queries[i][1];
            long ways = 1;

            while (k > 1) {
                int p = spf[k];
                int e = 0;
                while (k % p == 0) {
                    k /= p;
                    e++;
                }
                long comb = (long)fact[n + e - 1] * invFact[e] % Mod;
                comb = comb * ModInverse(fact[n - 1]) % Mod;
                ways = ways * comb % Mod;
            }

            ans[i] = (int)ways;
        }

        return ans;
    }

    private static long ModInverse(long a) {
        long res = 1;
        long exp = Mod - 2;
        while (exp > 0) {
            if ((exp & 1) != 0) {
                res = res * a % Mod;
            }
            a = a * a % Mod;
            exp >>= 1;
        }
        return res;
    }
}