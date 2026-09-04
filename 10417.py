from typing import List

class Solution:
    def pacificAtlantic(self, heights: List[List[int]]) -> List[List[int]]:
        if not heights or not heights[0]:
            return []

        m, n = len(heights), len(heights[0])
        p_reachable = set()
        a_reachable = set()

        def dfs(r, c, reachable, prev_height):
            if (r < 0 or c < 0 or r == m or c == n or 
                (r, c) in reachable or heights[r][c] < prev_height):
                return
            
            reachable.add((r, c))
            current_height = heights[r][c]
            
            dfs(r + 1, c, reachable, current_height)
            dfs(r - 1, c, reachable, current_height)
            dfs(r, c + 1, reachable, current_height)
            dfs(r, c - 1, reachable, current_height)

        for i in range(m):
            dfs(i, 0, p_reachable, heights[i][0])
            dfs(i, n - 1, a_reachable, heights[i][n - 1])
            
        for j in range(n):
            dfs(0, j, p_reachable, heights[0][j])
            dfs(m - 1, j, a_reachable, heights[m - 1][j])

        return [list(pos) for pos in p_reachable.intersection(a_reachable)]