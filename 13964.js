var minLights = function(lights) {
    const n = lights.length;
    const reach = new Int32Array(n).fill(-1);

    for (let i = 0; i < n; i++) {
        const v = lights[i];
        if (v > 0) {
            const l = i > v ? i - v : 0;
            const r = i + v < n ? i + v : n - 1;
            if (r > reach[l]) {
                reach[l] = r;
            }
        }
    }

    let covered = -1;
    let idx = 0;
    let best = -1;
    let added = 0;

    while (covered < n - 1) {
        const limit = covered + 1;
        while (idx <= limit && idx < n) {
            if (reach[idx] > best) {
                best = reach[idx];
            }
            idx++;
        }

        if (best > covered) {
            covered = best;
        } else {
            added++;
            const nextCovered = covered + 3;
            covered = nextCovered < n - 1 ? nextCovered : n - 1;
        }
    }

    return added;
};