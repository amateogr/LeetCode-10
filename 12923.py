class Solution:
    def findChampion(self, grid: list[list[int]]) -> int:
        champ = 0
        for i in range(1, len(grid)):
            if not grid[champ][i]:
                champ = i
        return champ