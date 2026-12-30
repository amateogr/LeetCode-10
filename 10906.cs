using System;

public class Solution {
    public int SuperpalindromesInRange(string left, string right) {
        long l = long.Parse(left);
        long r = long.Parse(right);
        int count = 0;
        const int limit = 100000;

        for (int i = 1; i < limit; i++) {
            long p = i;
            int t = i / 10;
            while (t > 0) {
                p = p * 10 + t % 10;
                t /= 10;
            }
            long sq = p * p;
            if (sq > r) break;
            if (sq >= l && IsPalindrome(sq)) count++;
        }

        for (int i = 1; i < limit; i++) {
            long p = i;
            int t = i;
            while (t > 0) {
                p = p * 10 + t % 10;
                t /= 10;
            }
            long sq = p * p;
            if (sq > r) break;
            if (sq >= l && IsPalindrome(sq)) count++;
        }

        return count;
    }

    private static bool IsPalindrome(long x) {
        if (x < 0 || (x % 10 == 0 && x != 0)) return false;
        long rev = 0;
        while (x > rev) {
            rev = rev * 10 + x % 10;
            x /= 10;
        }
        return x == rev || x == rev / 10;
    }
}