import java.util.HashMap;

class Solution {
    public boolean checkSubarraySum(int[] nums, int k) {
        int n = nums.length;
        if (n < 2) {
            return false;
        }
        HashMap<Integer, Integer> map = new HashMap<>(n);
        map.put(0, -1);
        long prefixSum = 0;
        for (int i = 0; i < n; i++) {
            prefixSum += nums[i];
            int rem = (int) (prefixSum % k);
            Integer prevIndex = map.get(rem);
            if (prevIndex != null) {
                if (i - prevIndex >= 2) {
                    return true;
                }
            } else {
                map.put(rem, i);
            }
        }
        return false;
    }
}