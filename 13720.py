from collections import Counter


class Solution:

  def lexGreaterPermutation(self, s: str, target: str) -> str:
    n = len(s)
    cnt = Counter(s)
    for i in range(n - 1, -1, -1):
      prefix = target[:i]
      c = cnt.copy()
      valid = True
      for ch in prefix:
        if c[ch] > 0:
          c[ch] -= 1
        else:
          valid = False
          break
      if not valid:
        continue
      target_char = target[i]
      candidates = [
          ch for ch, count in c.items() if count > 0 and ch > target_char
      ]
      if not candidates:
        continue
      chosen = min(candidates)
      c[chosen] -= 1
      suffix = sorted(c.elements())
      return prefix + chosen + "".join(suffix)
    return ""