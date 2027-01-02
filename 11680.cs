public class Solution {
    public int ConcatenatedBinary(int n) {
        const int Mod = 1_000_000_007;
        long ans = 0;
        int bits = 0;

        for (int i = 1; i <= n; i++) {
            if ((i & (i - 1)) == 0) {
                bits++;
            }
            ans = ((ans << bits) + i) % Mod;
        }

        return (int)ans;
    }
}