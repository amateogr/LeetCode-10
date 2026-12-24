class Solution {
public:
    int countValidWords(string sentence) {
        int ans = 0, n = sentence.size();

        for (int i = 0; i < n;) {
            while (i < n && sentence[i] == ' ') ++i;
            if (i == n) break;

            int j = i;
            while (j < n && sentence[j] != ' ') ++j;

            bool valid = true;
            int hyphens = 0, punctuation = 0;

            for (int k = i; k < j && valid; ++k) {
                char c = sentence[k];

                if (c >= 'a' && c <= 'z') continue;

                if (c == '-') {
                    if (++hyphens > 1 || k == i || k == j - 1 ||
                        sentence[k - 1] < 'a' || sentence[k - 1] > 'z' ||
                        sentence[k + 1] < 'a' || sentence[k + 1] > 'z')
                        valid = false;
                } 
                else if (c == '!' || c == '.' || c == ',') {
                    if (++punctuation > 1 || k != j - 1)
                        valid = false;
                } 
                else {
                    valid = false;
                }
            }

            ans += valid;
            i = j;
        }

        return ans;
    }
};