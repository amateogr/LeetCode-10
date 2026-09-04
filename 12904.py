class Solution:
    def shortestBeautifulSubstring(self, s: str, k: int) -> str:
        ones = [i for i, char in enumerate(s) if char == '1']
        
        if len(ones) < k:
            return ""
        
        res = ""
        min_len = float('inf')
        
        for i in range(len(ones) - k + 1):
            start = ones[i]
            end = ones[i + k - 1]
            length = end - start + 1
            sub = s[start:end + 1]
            
            if length < min_len:
                min_len = length
                res = sub
            elif length == min_len:
                if sub < res:
                    res = sub
                    
        return res