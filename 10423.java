class Solution {
    public String originalDigits(String s) {
        int[] count = new int[26];
        int n = s.length();
        for (int i = 0; i < n; i++) {
            count[s.charAt(i) - 'a']++;
        }

        int[] digit = new int[10];
        digit[0] = count['z' - 'a'];
        digit[2] = count['w' - 'a'];
        digit[4] = count['u' - 'a'];
        digit[6] = count['x' - 'a'];
        digit[8] = count['g' - 'a'];

        digit[3] = count['h' - 'a'] - digit[8];
        digit[5] = count['f' - 'a'] - digit[4];
        digit[7] = count['s' - 'a'] - digit[6];
        digit[1] = count['o' - 'a'] - digit[0] - digit[2] - digit[4];
        digit[9] = count['i' - 'a'] - digit[5] - digit[6] - digit[8];

        int total = 0;
        for (int d : digit) {
            total += d;
        }

        char[] out = new char[total];
        int idx = 0;
        for (int d = 0; d < 10; d++) {
            int c = digit[d];
            char ch = (char) ('0' + d);
            while (c-- > 0) {
                out[idx++] = ch;
            }
        }
        return new String(out);
    }
}