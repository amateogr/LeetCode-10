public class Solution {
    public long MinimumCost(int cost1, int cost2, int costBoth, int need1, int need2) {
        long c1 = cost1;
        long c2 = cost2;
        long cb = costBoth;
        long n1 = need1;
        long n2 = need2;

        long minBoth = n1 < n2 ? n1 : n2;
        long maxBoth = n1 > n2 ? n1 : n2;

        long onlySeparate = n1 * c1 + n2 * c2;
        long mixed = minBoth * cb + (n1 - minBoth) * c1 + (n2 - minBoth) * c2;
        long allBoth = maxBoth * cb;

        long ans = onlySeparate < mixed ? onlySeparate : mixed;
        return ans < allBoth ? ans : allBoth;
    }
}