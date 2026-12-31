public class Solution
{
    public bool IsSolvable(string[] words, string result)
    {
        int maxWordLen = 0;
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > maxWordLen)
            {
                maxWordLen = words[i].Length;
            }
        }

        int resLen = result.Length;
        if (resLen < maxWordLen || resLen > maxWordLen + 1)
        {
            return false;
        }

        int maxLen = resLen > maxWordLen ? resLen : maxWordLen;
        Span<int> map = stackalloc int[26];
        map.Fill(-1);
        Span<bool> leadingZero = stackalloc bool[26];

        for (int i = 0; i < words.Length; i++)
        {
            string w = words[i];
            if (w.Length > 1)
            {
                leadingZero[w[0] - 'A'] = true;
            }
        }

        if (resLen > 1)
        {
            leadingZero[result[0] - 'A'] = true;
        }

        return Dfs(0, 0, 0, 0, maxLen, words, result, map, leadingZero);
    }

    private static bool Dfs(
        int col,
        int wordIdx,
        int carry,
        int usedMask,
        int maxLen,
        string[] words,
        string result,
        Span<int> map,
        Span<bool> leadingZero)
    {
        if (col == maxLen)
        {
            return carry == 0;
        }

        if (wordIdx == words.Length)
        {
            int digit = carry % 10;
            int nextCarry = carry / 10;

            if (col >= result.Length)
            {
                return digit == 0 && Dfs(col + 1, 0, nextCarry, usedMask, maxLen, words, result, map, leadingZero);
            }

            int ch = result[result.Length - 1 - col] - 'A';
            int mapped = map[ch];
            if (mapped != -1)
            {
                return mapped == digit && Dfs(col + 1, 0, nextCarry, usedMask, maxLen, words, result, map, leadingZero);
            }

            int bit = 1 << digit;
            if ((usedMask & bit) != 0 || (digit == 0 && leadingZero[ch]))
            {
                return false;
            }

            map[ch] = digit;
            bool ok = Dfs(col + 1, 0, nextCarry, usedMask | bit, maxLen, words, result, map, leadingZero);
            map[ch] = -1;
            return ok;
        }

        string word = words[wordIdx];
        if (col >= word.Length)
        {
            return Dfs(col, wordIdx + 1, carry, usedMask, maxLen, words, result, map, leadingZero);
        }

        int wCh = word[word.Length - 1 - col] - 'A';
        int wMapped = map[wCh];
        if (wMapped != -1)
        {
            return Dfs(col, wordIdx + 1, carry + wMapped, usedMask, maxLen, words, result, map, leadingZero);
        }

        for (int d = 0; d < 10; d++)
        {
            int bit = 1 << d;
            if ((usedMask & bit) != 0 || (d == 0 && leadingZero[wCh]))
            {
                continue;
            }

            map[wCh] = d;
            if (Dfs(col, wordIdx + 1, carry + d, usedMask | bit, maxLen, words, result, map, leadingZero))
            {
                return true;
            }
            map[wCh] = -1;
        }

        return false;
    }
}