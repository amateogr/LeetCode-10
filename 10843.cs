class Solution
{
    public void FindSecretWord(string[] words, Master master)
    {
        int n = words.Length;
        byte[] matches = new byte[n * n];

        for (int i = 0; i < n; i++)
        {
            string a = words[i];
            int row = i * n;
            matches[row + i] = 6;

            for (int j = i + 1; j < n; j++)
            {
                string b = words[j];
                byte m = 0;
                if (a[0] == b[0]) m++;
                if (a[1] == b[1]) m++;
                if (a[2] == b[2]) m++;
                if (a[3] == b[3]) m++;
                if (a[4] == b[4]) m++;
                if (a[5] == b[5]) m++;

                matches[row + j] = m;
                matches[j * n + i] = m;
            }
        }

        int[] candidates = new int[n];
        for (int i = 0; i < n; i++)
        {
            candidates[i] = i;
        }

        int count = n;
        Span<int> buckets = stackalloc int[7];

        while (count > 0)
        {
            int bestIdx = candidates[0];
            int bestWorst = int.MaxValue;
            bool bestInCandidates = true;

            for (int i = 0; i < n; i++)
            {
                buckets.Clear();
                int row = i * n;
                int worst = 0;

                for (int c = 0; c < count; c++)
                {
                    int m = matches[row + candidates[c]];
                    int size = ++buckets[m];
                    if (size > worst)
                    {
                        worst = size;
                    }
                }

                bool inCandidates = false;
                for (int c = 0; c < count; c++)
                {
                    if (candidates[c] == i)
                    {
                        inCandidates = true;
                        break;
                    }
                }

                if (worst < bestWorst || (worst == bestWorst && inCandidates && !bestInCandidates))
                {
                    bestWorst = worst;
                    bestIdx = i;
                    bestInCandidates = inCandidates;
                }
            }

            int score = master.Guess(words[bestIdx]);
            if (score == 6)
            {
                return;
            }

            int nextCount = 0;
            int guessRow = bestIdx * n;
            for (int c = 0; c < count; c++)
            {
                int cand = candidates[c];
                if (cand != bestIdx && matches[guessRow + cand] == score)
                {
                    candidates[nextCount++] = cand;
                }
            }

            count = nextCount;
        }
    }
}