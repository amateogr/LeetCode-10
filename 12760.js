var longestAlternatingSubarray = function(nums, threshold) {
    let best = 0;
    let cur = 0;
    let prevParity = -1;
    for (let i = 0, n = nums.length; i < n; i++) {
        const x = nums[i];
        if (x > threshold) {
            cur = 0;
            prevParity = -1;
            continue;
        }
        const parity = x & 1;
        if (cur > 0 && parity !== prevParity) {
            cur++;
        } else {
            cur = parity === 0 ? 1 : 0;
        }
        prevParity = parity;
        if (cur > best) best = cur;
    }
    return best;
};