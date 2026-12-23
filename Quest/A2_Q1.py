class Solution:
    def findErrorNums(self, nums: List[int]) -> List[int]:
        dup = -1
        for n in nums:
            if nums[abs(n) - 1] < 0:
                dup = abs(n)
            else:
                nums[abs(n) - 1] *= -1
        for i in range(len(nums)):
            if nums[i] > 0:
                return [dup, i + 1]