public class Solution {
    public int CatMouseGame(int[][] graph) {
        int n = graph.Length;
        int stride = n << 1;
        int total = n * stride;

        byte[] color = new byte[total];
        byte[] degree = new byte[total];
        int[] queue = new int[total];
        int head = 0, tail = 0;

        for (int m = 0; m < n; m++) {
            int mBase = m * stride;
            int mDeg = graph[m].Length;
            for (int c = 1; c < n; c++) {
                int cDeg = graph[c].Length;
                int[] cAdj = graph[c];
                for (int i = 0; i < cDeg; i++) {
                    if (cAdj[i] == 0) {
                        cDeg--;
                        break;
                    }
                }
                int idx = mBase + (c << 1);
                degree[idx] = (byte)mDeg;
                degree[idx | 1] = (byte)cDeg;
            }
        }

        for (int i = 1; i < n; i++) {
            int holeIdx0 = i << 1;
            int holeIdx1 = holeIdx0 | 1;
            if (color[holeIdx0] == 0) {
                color[holeIdx0] = 1;
                queue[tail++] = holeIdx0;
            }
            if (color[holeIdx1] == 0) {
                color[holeIdx1] = 1;
                queue[tail++] = holeIdx1;
            }

            int catIdx = i * stride + (i << 1);
            int catIdx0 = catIdx;
            int catIdx1 = catIdx | 1;
            if (color[catIdx0] == 0) {
                color[catIdx0] = 2;
                queue[tail++] = catIdx0;
            }
            if (color[catIdx1] == 0) {
                color[catIdx1] = 2;
                queue[tail++] = catIdx1;
            }
        }

        int startIdx = 1 * stride + (2 << 1);

        while (head < tail) {
            int state = queue[head++];
            byte col = color[state];
            if (state == startIdx) {
                return col;
            }

            int turn = state & 1;
            int c = (state >> 1) % n;
            int m = (state >> 1) / n;

            if (turn == 0) {
                int[] cAdj = graph[c];
                int cLen = cAdj.Length;
                int mBase = m * stride;
                byte winCol = 2;
                byte loseCol = 1;
                for (int i = 0; i < cLen; i++) {
                    int pc = cAdj[i];
                    if (pc == 0) continue;
                    int pIdx = mBase + (pc << 1) | 1;
                    if (color[pIdx] != 0) continue;
                    if (col == winCol) {
                        color[pIdx] = winCol;
                        queue[tail++] = pIdx;
                    } else if (--degree[pIdx] == 0) {
                        color[pIdx] = loseCol;
                        queue[tail++] = pIdx;
                    }
                }
            } else {
                int[] mAdj = graph[m];
                int mLen = mAdj.Length;
                int cOffset = c << 1;
                byte winCol = 1;
                byte loseCol = 2;
                for (int i = 0; i < mLen; i++) {
                    int pm = mAdj[i];
                    int pIdx = pm * stride + cOffset;
                    if (color[pIdx] != 0) continue;
                    if (col == winCol) {
                        color[pIdx] = winCol;
                        queue[tail++] = pIdx;
                    } else if (--degree[pIdx] == 0) {
                        color[pIdx] = loseCol;
                        queue[tail++] = pIdx;
                    }
                }
            }
        }

        return color[startIdx];
    }
}