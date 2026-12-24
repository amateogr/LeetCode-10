class Solution {
public:
    bool hasMatch(string s, string p) {
        size_t k = p.find('*');
        size_t pos = s.find(p.data(), 0, k);

        return pos != string::npos &&
               s.find(p.data() + k + 1, pos + k, p.size() - k - 1) != string::npos;
    }
};