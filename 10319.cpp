class Solution {
public:
int bulbSwitch(int n) {
int r = (int)sqrt(n);
while (1LL * (r + 1) * (r + 1) <= n) ++r;
while (1LL * r * r > n) --r;
return r;
}
};