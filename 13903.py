from typing import List

class Solution:
    def firstStableIndex(self, nums: List[int], k: int) -> int:
        n = len(nums)
        right_min = [0] * n
        right_min[-1] = nums[-1]
        
        for i in range(n - 2, -1, -1):
            right_min[i] = min(right_min[i + 1], nums[i])
            
        current_max = float('-inf')
        
        for i in range(n):
            current_max = max(current_max, nums[i])
            if current_max - right_min[i] <= k:
                return i
                
        return -1