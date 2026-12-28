class Solution {
    public int kthFactor(int n, int k) {
        int i = 1;
        while (i < n / i) {
            if (n % i == 0 && --k == 0) {
                return i;
            }
            i++;
        }
        if (i * i != n) {
            i--;
        }
        while (i >= 1) {
            if (n % i == 0 && --k == 0) {
                return n / i;
            }
            i--;
        }
        return -1;
    }
}