class Solution {
public:
    bool equalFrequency(string word) {
        int cnt[26] = {};

        for (char c : word)
            ++cnt[c - 'a'];

        for (int i = 0; i < 26; ++i) {
            if (cnt[i] == 0) continue;

            --cnt[i];

            int freq = 0;
            bool valid = true;

            for (int j = 0; j < 26; ++j) {
                if (cnt[j] == 0) continue;

                if (freq == 0)
                    freq = cnt[j];
                else if (cnt[j] != freq) {
                    valid = false;
                    break;
                }
            }

            ++cnt[i];

            if (valid) return true;
        }

        return false;
    }
};