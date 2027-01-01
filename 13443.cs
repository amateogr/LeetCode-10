public class Solution {
    public int MaxDistance(string s, int k) {
        int n = 0, sou = 0, e = 0, w = 0, ans = 0;
        for (int i = 0; i < s.Length; i++) {
            switch (s[i]) {
                case 'N': n++; break;
                case 'S': sou++; break;
                case 'E': e++; break;
                default: w++; break;
            }
            int x = e > w ? e - w : w - e;
            int y = n > sou ? n - sou : sou - n;
            int opp = (e < w ? e : w) + (n < sou ? n : sou);
            int cur = x + y + (k < opp ? k : opp) * 2;
            int cap = i + 1;
            if (cur > cap) cur = cap;
            if (cur > ans) ans = cur;
        }
        return ans;
    }
}