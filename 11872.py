class Solution:
    def stoneGameVIII(self, stones: list[int]) -> int:
        total = sum(stones)
        res = total
        for i in range(len(stones) - 1, 1, -1):
            total -= stones[i]
            if total - res > res:
                res = total - res
        return res