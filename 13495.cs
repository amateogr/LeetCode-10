public class Solution
{
    public long MinOperations(int[][] queries)
    {
        long totalOperations = 0;

        for (int i = 0; i < queries.Length; i++)
        {
            long l = queries[i][0];
            long r = queries[i][1];

            long prefixR = PrefixOps(r);
            long prefixL = PrefixOps(l - 1);
            long prefixPrevR = PrefixOps(r - 1);

            long sumOps = prefixR - prefixL;
            long maxOps = prefixR - prefixPrevR;
            long pairOps = (sumOps + 1) >> 1;

            totalOperations += pairOps > maxOps ? pairOps : maxOps;
        }

        return totalOperations;
    }

    private static long PrefixOps(long n)
    {
        if (n <= 0)
        {
            return 0;
        }

        long total = 0;
        long power = 1;
        long depth = 1;

        while (power <= n)
        {
            long nextPower = power << 2;
            long upper = nextPower - 1 < n ? nextPower - 1 : n;
            total += (upper - power + 1) * depth;
            power = nextPower;
            depth++;
        }

        return total;
    }
}