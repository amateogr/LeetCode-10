public class Solution {
    public int SecondHighest(string s) {
        int first = -1;
        int second = -1;

        for (int i = 0; i < s.Length; i++) {
            char c = s[i];
            if ((uint)(c - '0') <= 9u) {
                int d = c - '0';
                if (d > first) {
                    second = first;
                    first = d;
                    if (first == 9 && second == 8) {
                        return 8;
                    }
                } else if (d < first && d > second) {
                    second = d;
                }
            }
        }

        return second;
    }
}