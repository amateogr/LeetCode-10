public class Solution {
    public string OrderlyQueue(string s, int k) {
        int n = s.Length;
        if (k > 1) {
            int[] counts = new int[26];
            for (int idx = 0; idx < n; idx++) {
                counts[s[idx] - 'a']++;
            }
            return string.Create(n, counts, static (dst, freq) => {
                int pos = 0;
                for (int c = 0; c < 26; c++) {
                    int count = freq[c];
                    if (count > 0) {
                        dst.Slice(pos, count).Fill((char)('a' + c));
                        pos += count;
                    }
                }
            });
        }

        int i = 0, j = 1, offset = 0;
        while (i < n && j < n && offset < n) {
            char a = s[(i + offset) % n];
            char b = s[(j + offset) % n];
            if (a == b) {
                offset++;
            } else {
                if (a > b) i += offset + 1;
                else j += offset + 1;
                if (i == j) j++;
                offset = 0;
            }
        }

        int start = i < j ? i : j;
        return string.Create(n, (s, start), static (dst, state) => {
            var (str, idx) = state;
            int tail = str.Length - idx;
            str.AsSpan(idx, tail).CopyTo(dst);
            str.AsSpan(0, idx).CopyTo(dst.Slice(tail));
        });
    }
}