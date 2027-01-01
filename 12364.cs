public class Solution {
    public long CountBadPairs(int[] nums) {
        long n = nums.Length;
        var freq = new Dictionary<int, int>(nums.Length);
        long goodPairs = 0;

        for (int i = 0; i < n; i++) {
            int key = nums[i] - i;
            if (freq.TryGetValue(key, out int count)) {
                goodPairs += count;
                freq[key] = count + 1;
            } else {
                freq[key] = 1;
            }
        }

        return n * (n - 1) / 2 - goodPairs;
    }
}