var minMaxSums = function(nums, k) {
    const MOD = 1000000007n, n = nums.length, r = k - 1;
    nums.sort((a, b) => a - b);
    const fact = Array(n + 1), inv = Array(n + 1);
    fact[0] = 1n;
    for (let i = 1; i <= n; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
    const pow = (b, e) => {
        let res = 1n;
        for (b %= MOD; e > 0n; e >>= 1n, b = b * b % MOD) if (e & 1n) res = res * b % MOD;
        return res;
    };
    inv[n] = pow(fact[n], MOD - 2n);
    for (let i = n - 1; i >= 0; i--) inv[i] = inv[i + 1] * BigInt(i + 1) % MOD;
    const C = (m, j) => j < 0 || j > m ? 0n : fact[m] * inv[j] % MOD * inv[m - j] % MOD;
    let ways = 1n, ans = 0n;
    for (let i = 0; i < n; i++) {
        if (i) ways = (ways * 2n - (i - 1 >= r ? C(i - 1, r) : 0n) + MOD) % MOD;
        const v = BigInt(nums[i]);
        ans = (ans + ((v % MOD + MOD) % MOD) * ways) % MOD;
    }
    ways = 1n;
    for (let i = n - 1; i >= 0; i--) {
        const m = n - 1 - i;
        if (m) ways = (ways * 2n - (m - 1 >= r ? C(m - 1, r) : 0n) + MOD) % MOD;
        const v = BigInt(nums[i]);
        ans = (ans + ((v % MOD + MOD) % MOD) * ways) % MOD;
    }
    return Number(ans);
};