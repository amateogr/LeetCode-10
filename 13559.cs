using System;

public class Solution {
    private const int Mod = 1_000_000_007;

    public int[] AssignEdgeWeights(int[][] edges, int[][] queries) {
        int n = edges.Length + 1;
        int[] head = new int[n + 1];
        Array.Fill(head, -1);
        int m = edges.Length << 1;
        int[] to = new int[m];
        int[] next = new int[m];
        int edgeIdx = 0;

        for (int i = 0; i < edges.Length; i++) {
            int u = edges[i][0];
            int v = edges[i][1];
            to[edgeIdx] = v;
            next[edgeIdx] = head[u];
            head[u] = edgeIdx++;
            to[edgeIdx] = u;
            next[edgeIdx] = head[v];
            head[v] = edgeIdx++;
        }

        int log = 1;
        while ((1 << log) <= n) log++;

        int[] depth = new int[n + 1];
        int[,] up = new int[log, n + 1];
        int[] stack = new int[n];
        int top = 0;
        stack[top++] = 1;
        up[0, 1] = 0;

        while (top > 0) {
            int u = stack[--top];
            int p = up[0, u];
            int d = depth[u] + 1;
            for (int e = head[u]; e != -1; e = next[e]) {
                int v = to[e];
                if (v == p) continue;
                up[0, v] = u;
                depth[v] = d;
                stack[top++] = v;
            }
        }

        for (int k = 1; k < log; k++) {
            for (int v = 1; v <= n; v++) {
                int prev = up[k - 1, v];
                up[k, v] = prev == 0 ? 0 : up[k - 1, prev];
            }
        }

        int[] pow2 = new int[n + 1];
        pow2[0] = 1;
        for (int i = 1; i <= n; i++) {
            pow2[i] = (pow2[i - 1] << 1);
            if (pow2[i] >= Mod) pow2[i] -= Mod;
        }

        int qLen = queries.Length;
        int[] ans = new int[qLen];

        for (int i = 0; i < qLen; i++) {
            int u = queries[i][0];
            int v = queries[i][1];
            if (u == v) {
                ans[i] = 0;
                continue;
            }

            int lca = Lca(u, v, depth, up, log);
            int dist = depth[u] + depth[v] - (depth[lca] << 1);
            ans[i] = pow2[dist - 1];
        }

        return ans;
    }

    private static int Lca(int u, int v, int[] depth, int[,] up, int log) {
        if (depth[u] < depth[v]) {
            int tmp = u;
            u = v;
            v = tmp;
        }

        int diff = depth[u] - depth[v];
        for (int k = 0; k < log; k++) {
            if (((diff >> k) & 1) != 0) u = up[k, u];
        }

        if (u == v) return u;

        for (int k = log - 1; k >= 0; k--) {
            if (up[k, u] != up[k, v]) {
                u = up[k, u];
                v = up[k, v];
            }
        }

        return up[0, u];
    }
}