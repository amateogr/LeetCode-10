using System.Text;

public class Solution {
    public string OptimalDivision(int[] nums) {
        int n = nums.Length;
        if (n == 1) return nums[0].ToString();
        if (n == 2) return $"{nums[0]}/{nums[1]}";

        var sb = new StringBuilder(n * 5);
        sb.Append(nums[0]).Append("/(").Append(nums[1]);
        for (int i = 2; i < n; i++) {
            sb.Append('/').Append(nums[i]);
        }
        sb.Append(')');
        return sb.ToString();
    }
}