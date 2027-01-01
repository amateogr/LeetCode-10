public class Solution {
    public long DistributeCandies(int n, int limit) {
        long total = Comb2(n + 2L);
        long oneExceed = Comb2(n - limit + 1L);
        long twoExceed = Comb2(n - 2L * limit);
        long threeExceed = Comb2(n - 3L * limit - 1L);
        return total - 3L * oneExceed + 3L * twoExceed - threeExceed;
    }

    private static long Comb2(long x) {
        return x < 2L ? 0L : x * (x - 1L) / 2L;
    }
}