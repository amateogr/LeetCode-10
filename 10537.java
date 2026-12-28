class Solution {
    public String complexNumberMultiply(String num1, String num2) {
        int p1 = num1.indexOf('+');
        int a = parseInt(num1, 0, p1);
        int b = parseInt(num1, p1 + 1, num1.length() - 1);

        int p2 = num2.indexOf('+');
        int c = parseInt(num2, 0, p2);
        int d = parseInt(num2, p2 + 1, num2.length() - 1);

        int real = a * c - b * d;
        int imag = a * d + b * c;

        StringBuilder sb = new StringBuilder(16);
        sb.append(real).append('+').append(imag).append('i');
        return sb.toString();
    }

    private int parseInt(String s, int start, int end) {
        int sign = 1;
        int i = start;
        char ch = s.charAt(i);
        if (ch == '-') {
            sign = -1;
            i++;
        } else if (ch == '+') {
            i++;
        }
        int val = 0;
        while (i < end) {
            val = val * 10 + (s.charAt(i) - '0');
            i++;
        }
        return sign * val;
    }
}