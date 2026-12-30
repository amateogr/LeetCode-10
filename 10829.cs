public class Solution
{
    public int ConsecutiveNumbersSum(int n)
    {
        int count = 0;
        long twiceN = (long)n << 1;

        for (long k = 1; k * (k - 1) < twiceN; k++)
        {
            long remainder = n - (k * (k - 1) >> 1);
            if (remainder % k == 0)
            {
                count++;
            }
        }

        return count;
    }
}