public class Solution {
    public int MaximumGroups(int[] grades) {
        return (int)((Math.Sqrt(1.0 + 8.0 * grades.Length) - 1.0) * 0.5);
    }
}