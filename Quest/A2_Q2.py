class Solution:
    def smallerNumbersThanCurrent(self, nums: List[int]) -> List[int]:
        c = [0] * 102
        for n in nums:
            c[n + 1] += 1
        for i in range(1, 102):
            c[i] += c[i - 1]
        return [c[n] for n in nums]