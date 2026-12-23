class Solution {
public:
    NestedInteger deserialize(string s) {
        int n = s.size();
        if (s[0] != '[') {
            int i = 0, sign = 1, val = 0;
            if (s[0] == '-') { sign = -1; i = 1; }
            for (; i < n; ++i) val = val * 10 + (s[i] - '0');
            return NestedInteger(sign * val);
        }
        NestedInteger root;
        vector<NestedInteger*> st;
        st.push_back(&root);
        for (int i = 1; i < n; ++i) {
            char c = s[i];
            if (c == '[') {
                NestedInteger* cur = st.back();
                cur->add(NestedInteger());
                st.push_back(&const_cast<vector<NestedInteger>&>(cur->getList()).back());
            } else if (c == ']') {
                st.pop_back();
            } else if (c != ',') {
                int sign = 1;
                if (c == '-') { sign = -1; ++i; }
                int val = 0;
                while (s[i] >= '0' && s[i] <= '9') val = val * 10 + (s[i++] - '0');
                --i;
                st.back()->add(NestedInteger(sign * val));
            }
        }
        return root;
    }
};