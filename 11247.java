class Solution {
    public int minimumSwap(String s1, String s2) {
        int xy = 0;
        int yx = 0;
        int n = s1.length();
        for (int i = 0; i < n; i++) {
            char c1 = s1.charAt(i);
            char c2 = s2.charAt(i);
            if (c1 != c2) {
                if (c1 == 'x') {
                    xy++;
                } else {
                    yx++;
                }
            }
        }
        if (((xy + yx) & 1) != 0) {
            return -1;
        }
        return (xy >> 1) + (yx >> 1) + ((xy & 1) << 1);
    }
}