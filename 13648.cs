public class Solution {
    public int MinSensors(int n, int m, int k) {
        int span = (k << 1) + 1;
        return ((n + span - 1) / span) * ((m + span - 1) / span);
    }
}