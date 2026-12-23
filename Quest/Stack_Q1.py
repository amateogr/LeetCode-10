class Solution:
    def buildArray(self, target: List[int], n: int) -> List[str]:
        res, curr = [], 1
        for x in target:
            res.extend(["Push", "Pop"] * (x - curr) + ["Push"])
            curr = x + 1
        return res