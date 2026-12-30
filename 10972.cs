public class Solution {
    public bool IsRationalEqual(string s, string t) {
        (long numS, long denS) = Parse(s);
        (long numT, long denT) = Parse(t);
        return numS == numT && denS == denT;
    }

    private static (long num, long den) Parse(string s) {
        int n = s.Length;
        int i = 0;

        long intVal = 0;
        while (i < n && s[i] != '.' && s[i] != '(') {
            intVal = intVal * 10 + (s[i] - '0');
            i++;
        }

        long nonRepVal = 0;
        long nonRepPow = 1;
        if (i < n && s[i] == '.') {
            i++;
            while (i < n && s[i] != '(') {
                nonRepVal = nonRepVal * 10 + (s[i] - '0');
                nonRepPow *= 10;
                i++;
            }
        }

        long repVal = 0;
        long repPow = 1;
        if (i < n && s[i] == '(') {
            i++;
            while (i < n && s[i] != ')') {
                repVal = repVal * 10 + (s[i] - '0');
                repPow *= 10;
                i++;
            }
        }

        long num;
        long den;
        if (repPow == 1 || repVal == 0) {
            num = intVal * nonRepPow + nonRepVal;
            den = nonRepPow;
        } else {
            long repDen = repPow - 1;
            num = (intVal * nonRepPow + nonRepVal) * repDen + repVal;
            den = nonRepPow * repDen;
        }

        long g = Gcd(num, den);
        return (num / g, den / g);
    }

    private static long Gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}