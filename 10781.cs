public class Solution {
    public int NumRabbits(int[] answers) {
        Span<int> remaining = stackalloc int[1000];
        int total = 0;

        for (int i = 0; i < answers.Length; i++) {
            int x = answers[i];
            if (remaining[x] == 0) {
                total += x + 1;
                remaining[x] = x;
            } else {
                remaining[x]--;
            }
        }

        return total;
    }
}