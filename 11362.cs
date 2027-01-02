public class Solution {
    public int[] ClosestDivisors(int num) {
        (int a1, int b1) = ClosestPair(num + 1);
        (int a2, int b2) = ClosestPair(num + 2);

        return (b1 - a1) <= (b2 - a2)
            ? new int[] { a1, b1 }
            : new int[] { a2, b2 };
    }

    private static (int, int) ClosestPair(int n) {
        int d = (int)System.Math.Sqrt(n);
        while (n % d != 0) {
            d--;
        }
        return (d, n / d);
    }
}