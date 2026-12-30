public class Solution {
    public int[] ThreeEqualParts(int[] arr) {
        int n = arr.Length;
        int ones = 0;

        for (int i = 0; i < n; i++) {
            ones += arr[i];
        }

        if (ones == 0) {
            return new int[] { 0, n - 1 };
        }

        if (ones % 3 != 0) {
            return new int[] { -1, -1 };
        }

        int k = ones / 3;
        int first = -1, second = -1, third = -1;
        int count = 0;

        for (int i = 0; i < n; i++) {
            if (arr[i] == 1) {
                if (count == 0) first = i;
                else if (count == k) second = i;
                else if (count == 2 * k) third = i;
                count++;
            }
        }

        while (third < n && arr[first] == arr[second] && arr[second] == arr[third]) {
            first++;
            second++;
            third++;
        }

        if (third == n) {
            return new int[] { first - 1, second };
        }

        return new int[] { -1, -1 };
    }
}