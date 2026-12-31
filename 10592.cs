public class Solution
{
    public string FractionAddition(string expression)
    {
        long num = 0;
        long den = 1;
        int i = 0;
        int n = expression.Length;

        while (i < n)
        {
            int sign = 1;
            if (expression[i] == '+' || expression[i] == '-')
            {
                sign = expression[i] == '-' ? -1 : 1;
                i++;
            }

            long curNum = 0;
            while (i < n && (uint)(expression[i] - '0') <= 9u)
            {
                curNum = curNum * 10 + (expression[i] - '0');
                i++;
            }

            i++;

            long curDen = 0;
            while (i < n && (uint)(expression[i] - '0') <= 9u)
            {
                curDen = curDen * 10 + (expression[i] - '0');
                i++;
            }

            num = num * curDen + sign * curNum * den;
            den *= curDen;

            long g = Gcd(num < 0 ? -num : num, den);
            num /= g;
            den /= g;
        }

        return string.Concat(num, "/", den);
    }

    private static long Gcd(long a, long b)
    {
        while (b != 0)
        {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}