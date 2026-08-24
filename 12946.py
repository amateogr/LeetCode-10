from typing import List


class Solution:

  def areSimilar(self, mat: List[List[int]], k: int) -> bool:
    n = len(mat[0])
    k %= n
    if not k:
      return True
    return all(
        mat[i][j] == mat[i][(j + k) % n]
        if not i & 1
        else mat[i][j] == mat[i][(j - k) % n]
        for i in range(len(mat))
        for j in range(n)
    )