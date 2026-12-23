class Solution:
    def findMaxConsecutiveOnes(self, nums: list[int]) -> int:
        m = c = 0
        for n in nums:
            c = (c + 1) * n
            if c > m:
                m = c
        return m