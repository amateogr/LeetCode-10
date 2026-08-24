class Solution:
    def findMissingAndRepeatedValues(self, grid: list[list[int]]) -> list[int]:
        N = len(grid) ** 2
        S = N * (N + 1) // 2
        SS = N * (N + 1) * (2 * N + 1) // 6
        aS = aSS = 0
        for row in grid:
            for x in row:
                aS += x
                aSS += x * x
        diff = aS - S
        sum_ab = (aSS - SS) // diff
        a = (diff + sum_ab) // 2
        return [a, a - diff]