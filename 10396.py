from typing import List

class Solution:
    def maxRotateFunction(self, nums: List[int]) -> int:
        n = len(nums)
        total = sum(nums)
        curr = sum(i * num for i, num in enumerate(nums))
        max_val = curr
        
        for i in range(1, n):
            curr += total - n * nums[n - i]
            if curr > max_val:
                max_val = curr
                
        return max_val