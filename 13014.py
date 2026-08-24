class Solution:

  def minimumPushes(self, word: str) -> int:
    counts = [0] * 26
    for char in word:
      counts[ord(char) - 97] += 1
    counts.sort(reverse=True)
    return sum(freq * (i // 8 + 1) for i, freq in enumerate(counts) if freq > 0)