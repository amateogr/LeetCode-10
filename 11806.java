class Solution {
    public int reinitializePermutation(int n) {
        int ops = 0;
        int i = 1;
        do {
            i = (i * 2) % (n - 1);
            ops++;
        } while (i > 1);
        return ops;
    }
}