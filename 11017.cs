public class Solution {
    public string BaseNeg2(int n) {
        if (n == 0) {
            return "0";
        }

        Span<char> buffer = stackalloc char[32];
        int index = 32;

        while (n != 0) {
            buffer[--index] = (char)('0' + (n & 1));
            n = -(n >> 1);
        }

        return new string(buffer[index..]);
    }
}