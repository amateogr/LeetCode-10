var largestPalindrome = function(n, k) {
    if (k === 1 || k === 3 || k === 9) {
        return "9".repeat(n);
    }
    if (k === 2) {
        return n <= 2 ? "8".repeat(n) : "8" + "9".repeat(n - 2) + "8";
    }
    if (k === 5) {
        return n <= 2 ? "5".repeat(n) : "5" + "9".repeat(n - 2) + "5";
    }
    if (k === 4) {
        return n <= 4 ? "8".repeat(n) : "88" + "9".repeat(n - 4) + "88";
    }
    if (k === 8) {
        return n <= 6 ? "8".repeat(n) : "888" + "9".repeat(n - 6) + "888";
    }
    if (k === 6) {
        if (n === 1) return "6";
        if (n === 2) return "66";
        const half = n >> 1;
        const mid = n & 1;
        const rem = (2 * 8 + (half - 1) * 9 * 2 + (mid ? 8 : 0)) % 3;
        if (rem === 0) {
            const side = "8" + "9".repeat(half - 1);
            return side + (mid ? "8" : "") + side.split("").reverse().join("");
        }
        if (mid) {
            const center = rem === 1 ? "5" : "2";
            const side = "8" + "9".repeat(half - 1);
            return side + center + side.split("").reverse().join("");
        }
        const side = "8" + "9".repeat(half - 2) + (rem === 1 ? "7" : "8");
        return side + side.split("").reverse().join("");
    }
    const half = (n + 1) >> 1;
    const weights = new Uint8Array(half);
    let p = 1 % k;
    const pows = new Uint8Array(n);
    for (let i = 0; i < n; i++) {
        pows[i] = p;
        p = (p * 10) % k;
    }
    for (let i = 0; i < half; i++) {
        const j = n - 1 - i;
        weights[i] = i === j ? pows[i] : (pows[i] + pows[j]) % k;
    }
    const bad = new Uint8Array((half + 1) * k);
    const digits = new Uint8Array(half);
    function dfs(idx, rem) {
        if (idx === half) return rem === 0;
        const key = idx * k + rem;
        if (bad[key]) return false;
        const start = idx === 0 ? 1 : 0;
        const w = weights[idx];
        for (let d = 9; d >= start; d--) {
            const nextRem = (rem + d * w) % k;
            digits[idx] = d;
            if (dfs(idx + 1, nextRem)) return true;
        }
        bad[key] = 1;
        return false;
    }
    dfs(0, 0);
    const res = new Array(n);
    for (let i = 0; i < half; i++) {
        const ch = String.fromCharCode(48 + digits[i]);
        res[i] = ch;
        res[n - 1 - i] = ch;
    }
    return res.join("");
};