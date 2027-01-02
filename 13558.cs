public class Solution {
    private const int Mod = 1_000_000_007;

    public int AssignEdgeWeights(int[][] edges) {
        int m = edges.Length;
        int n = m + 1;

        int[] head = new int[n + 1];
        int[] to = new int[m * 2];
        int[] next = new int[m * 2];
        int edgeCount = 0;

        for (int i = 0; i < n + 1; i++) {
            head[i] = -1;
        }

        for (int i = 0; i < m; i++) {
            int u = edges[i][0];
            int v = edges[i][1];

            to[edgeCount] = v;
            next[edgeCount] = head[u];
            head[u] = edgeCount++;

            to[edgeCount] = u;
            next[edgeCount] = head[v];
            head[v] = edgeCount++;
        }

        int[] stackNode = new int[n];
        int[] stackParent = new int[n];
        int[] stackDepth = new int[n];
        int top = 0;

        stackNode[top] = 1;
        stackParent[top] = 0;
        stackDepth[top] = 0;
        top++;

        int maxDepth = 0;
        while (top > 0) {
            top--;
            int node = stackNode[top];
            int parent = stackParent[top];
            int depth = stackDepth[top];

            if (depth > maxDepth) {
                maxDepth = depth;
            }

            for (int e = head[node]; e != -1; e = next[e]) {
                int nxt = to[e];
                if (nxt != parent) {
                    stackNode[top] = nxt;
                    stackParent[top] = node;
                    stackDepth[top] = depth + 1;
                    top++;
                }
            }
        }

        long res = 1;
        long baseVal = 2;
        int exp = maxDepth - 1;
        while (exp > 0) {
            if ((exp & 1) != 0) {
                res = (res * baseVal) % Mod;
            }
            baseVal = (baseVal * baseVal) % Mod;
            exp >>= 1;
        }

        return (int)res;
    }
}