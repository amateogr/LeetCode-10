public class Solution {
    public int FindMinDifference(IList<string> timePoints) {
        int n = timePoints.Count;
        if (n > 1440) {
            return 0;
        }

        Span<bool> seen = stackalloc bool[1440];
        for (int i = 0; i < n; i++) {
            string t = timePoints[i];
            int minutes = ((t[0] - '0') * 10 + (t[1] - '0')) * 60 + ((t[3] - '0') * 10 + (t[4] - '0'));
            if (seen[minutes]) {
                return 0;
            }
            seen[minutes] = true;
        }

        int first = -1;
        int prev = -1;
        int minDiff = int.MaxValue;

        for (int i = 0; i < 1440; i++) {
            if (!seen[i]) {
                continue;
            }
            if (first == -1) {
                first = i;
            } else {
                int diff = i - prev;
                if (diff < minDiff) {
                    minDiff = diff;
                }
            }
            prev = i;
        }

        int wrapDiff = (first + 1440) - prev;
        return wrapDiff < minDiff ? wrapDiff : minDiff;
    }
}