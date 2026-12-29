class Solution {
    public String maxSumOfSquares(int num, int sum) {
        if (sum > num * 9) {
            return "";
        }
        char[] digits = new char[num];
        int i = 0;
        while (sum >= 9) {
            digits[i++] = '9';
            sum -= 9;
        }
        if (sum > 0) {
            digits[i++] = (char) ('0' + sum);
        }
        while (i < num) {
            digits[i++] = '0';
        }
        return new String(digits);
    }
}