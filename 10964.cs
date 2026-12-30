public class Solution {
    public int LeastOpsExpressTarget(int x, int target) {
        int pos = 0;
        int k = target % x;
        target /= x;
        int posCost = k * 2;
        int negCost = (x - k) * 2;

        while (target > 0) {
            pos++;
            k = target % x;
            target /= x;
            int nextPos = Math.Min(posCost + k * pos, negCost + (k + 1) * pos);
            int nextNeg = Math.Min(posCost + (x - k) * pos, negCost + (x - k - 1) * pos);
            posCost = nextPos;
            negCost = nextNeg;
        }

        return Math.Min(posCost, negCost + pos + 1) - 1;
    }
}