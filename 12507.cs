public class Solution {
    public int SmallestValue(int n) {
        while (true) {
            int temp = n;
            int sum = 0;
            while (temp % 2 == 0) {
                sum += 2;
                temp /= 2;
            }
            for (int d = 3; d * d <= temp; d += 2) {
                while (temp % d == 0) {
                    sum += d;
                    temp /= d;
                }
            }
            if (temp > 1) {
                sum += temp;
            }
            if (sum == n) {
                return n;
            }
            n = sum;
        }
    }
}