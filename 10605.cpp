class Solution {
public:
    bool canPlaceFlowers(vector<int>& flowerbed, int n) {
        if (n == 0) return true;

        int prev = 0;
        int m = flowerbed.size();

        for (int i = 0; i < m; ++i) {
            if (flowerbed[i] == 0 && prev == 0 && (i == m - 1 || flowerbed[i + 1] == 0)) {
                if (--n == 0) return true;
                prev = 1;
            } else {
                prev = flowerbed[i];
            }
        }

        return false;
    }
};