public class Solution {
    public IList<bool> AreConnected(int n, int threshold, int[][] queries) {
        int qLen = queries.Length;
        var result = new bool[qLen];

        if (threshold == 0) {
            Array.Fill(result, true);
            return result;
        }

        if (threshold >= n) {
            return result;
        }

        var parent = new int[n + 1];
        Array.Fill(parent, -1);

        int limit = n >> 1;
        for (int z = threshold + 1; z <= limit; z++) {
            int root = Find(parent, z);
            for (int m = z << 1; m <= n; m += z) {
                Union(parent, root, m);
            }
        }

        for (int i = 0; i < qLen; i++) {
            int[] q = queries[i];
            result[i] = Find(parent, q[0]) == Find(parent, q[1]);
        }

        return result;
    }

    private static int Find(int[] parent, int x) {
        while (parent[x] >= 0) {
            int p = parent[x];
            if (parent[p] >= 0) {
                parent[x] = parent[p];
            }
            x = p;
        }
        return x;
    }

    private static void Union(int[] parent, int a, int b) {
        int ra = Find(parent, a);
        int rb = Find(parent, b);
        if (ra == rb) {
            return;
        }
        if (parent[ra] > parent[rb]) {
            int tmp = ra;
            ra = rb;
            rb = tmp;
        }
        parent[ra] += parent[rb];
        parent[rb] = ra;
    }
}