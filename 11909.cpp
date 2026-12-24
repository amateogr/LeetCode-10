class Solution {
public:
    bool canBeIncreasing(vector<int>& nums) {
        int n = nums.size(), idx = -1, cnt = 0;

        for (int i = 1; i < n; ++i) {
            if (nums[i] <= nums[i - 1]) {
                if (++cnt > 1) return false;
                idx = i;
            }
        }

        return cnt == 0 || idx == 1 || idx == n - 1 ||
               nums[idx] > nums[idx - 2] ||
               nums[idx + 1] > nums[idx - 1];
    }
};