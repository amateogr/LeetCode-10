public class Solution {
    public int MaxAbsValExpr(int[] arr1, int[] arr2) {
        int n = arr1.Length;
        int min1 = int.MaxValue, max1 = int.MinValue;
        int min2 = int.MaxValue, max2 = int.MinValue;
        int min3 = int.MaxValue, max3 = int.MinValue;
        int min4 = int.MaxValue, max4 = int.MinValue;

        for (int i = 0; i < n; i++) {
            int a = arr1[i];
            int b = arr2[i];

            int v1 = a + b + i;
            int v2 = a + b - i;
            int v3 = a - b + i;
            int v4 = a - b - i;

            if (v1 < min1) min1 = v1;
            if (v1 > max1) max1 = v1;
            if (v2 < min2) min2 = v2;
            if (v2 > max2) max2 = v2;
            if (v3 < min3) min3 = v3;
            if (v3 > max3) max3 = v3;
            if (v4 < min4) min4 = v4;
            if (v4 > max4) max4 = v4;
        }

        int d1 = max1 - min1;
        int d2 = max2 - min2;
        int d3 = max3 - min3;
        int d4 = max4 - min4;

        int res = d1 > d2 ? d1 : d2;
        if (d3 > res) res = d3;
        if (d4 > res) res = d4;
        return res;
    }
}