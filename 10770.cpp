class Solution {
    using Mono = vector<int>;
    using Poly = map<Mono, int>;
    struct Parser {
        const vector<string>& t;
        const unordered_map<string, int>& ev;
        const unordered_map<string, int>& id;
        size_t p = 0;
        Parser(const vector<string>& t, const unordered_map<string, int>& ev, const unordered_map<string, int>& id) : t(t), ev(ev), id(id) {}
        static void add(Poly& a, const Poly& b, int s) {
            for (const auto& [k, v] : b) {
                if (!v) continue;
                int& c = a[k];
                c += s * v;
                if (!c) a.erase(k);
            }
        }
        static Poly mul(const Poly& a, const Poly& b) {
            Poly r;
            for (const auto& [ka, va] : a)
                for (const auto& [kb, vb] : b) {
                    int c = va * vb;
                    if (!c) continue;
                    Mono m;
                    m.reserve(ka.size() + kb.size());
                    merge(ka.begin(), ka.end(), kb.begin(), kb.end(), back_inserter(m));
                    int& cur = r[m];
                    cur += c;
                    if (!cur) r.erase(m);
                }
            return r;
        }
        Poly expr() {
            Poly a = term();
            while (p < t.size() && (t[p] == "+" || t[p] == "-")) {
                int s = t[p] == "+" ? 1 : -1;
                ++p;
                add(a, term(), s);
            }
            return a;
        }
        Poly term() {
            Poly a = factor();
            while (p < t.size() && t[p] == "*") {
                ++p;
                a = mul(a, factor());
            }
            return a;
        }
        Poly factor() {
            if (t[p] == "(") {
                ++p;
                Poly a = expr();
                ++p;
                return a;
            }
            const string& s = t[p++];
            if (s[0] >= '0' && s[0] <= '9') {
                int v = stoi(s);
                return v ? Poly{{Mono{}, v}} : Poly{};
            }
            auto it = ev.find(s);
            if (it != ev.end()) return it->second ? Poly{{Mono{}, it->second}} : Poly{};
            return Poly{{Mono{id.at(s)}, 1}};
        }
    };
public:
    vector<string> basicCalculatorIV(string expression, vector<string>& evalvars, vector<int>& evalints) {
        unordered_map<string, int> ev;
        for (size_t i = 0; i < evalvars.size(); ++i) ev.emplace(evalvars[i], evalints[i]);
        vector<string> t;
        for (size_t i = 0; i < expression.size();) {
            char c = expression[i];
            if (c == ' ') { ++i; continue; }
            size_t j = i + 1;
            if (c >= 'a' && c <= 'z') {
                while (j < expression.size() && expression[j] >= 'a' && expression[j] <= 'z') ++j;
                t.push_back(expression.substr(i, j - i));
            } else if (c >= '0' && c <= '9') {
                while (j < expression.size() && expression[j] >= '0' && expression[j] <= '9') ++j;
                t.push_back(expression.substr(i, j - i));
            } else {
                t.emplace_back(1, c);
            }
            i = j;
        }
        vector<string> names;
        for (const auto& s : t)
            if (s[0] >= 'a' && s[0] <= 'z' && !ev.count(s)) names.push_back(s);
        sort(names.begin(), names.end());
        names.erase(unique(names.begin(), names.end()), names.end());
        unordered_map<string, int> id;
        for (int i = 0; i < (int)names.size(); ++i) id.emplace(names[i], i);
        Parser ps(t, ev, id);
        Poly r = ps.expr();
        vector<pair<const Mono*, int>> v;
        v.reserve(r.size());
        for (const auto& [k, c] : r) if (c) v.emplace_back(&k, c);
        stable_sort(v.begin(), v.end(), [](const auto& a, const auto& b) { return a.first->size() > b.first->size(); });
        vector<string> ans;
        ans.reserve(v.size());
        for (const auto& [k, c] : v) {
            string s = to_string(c);
            for (int i : *k) { s += '*'; s += names[i]; }
            ans.push_back(move(s));
        }
        return ans;
    }
};