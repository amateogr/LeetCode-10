public class Solution {
    public string KthDistinct(string[] arr, int k) {
        var counts = new Dictionary<string, int>(arr.Length);

        foreach (string s in arr) {
            counts[s] = counts.TryGetValue(s, out int c) ? c + 1 : 1;
        }

        foreach (string s in arr) {
            if (counts[s] == 1 && --k == 0) {
                return s;
            }
        }

        return string.Empty;
    }
}