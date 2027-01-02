using System;

public class Solution {
    public bool EscapeGhosts(int[][] ghosts, int[] target) {
        int tx = target[0];
        int ty = target[1];
        int playerDist = Math.Abs(tx) + Math.Abs(ty);

        for (int i = 0; i < ghosts.Length; i++) {
            int[] g = ghosts[i];
            if (Math.Abs(g[0] - tx) + Math.Abs(g[1] - ty) <= playerDist) {
                return false;
            }
        }

        return true;
    }
}