def get_happy_string(n, k)
  block = 1 << (n - 1)
  total = block * 3
  return "" if k > total

  k -= 1
  chars = ["a", "b", "c"]
  result = String.new(capacity: n)

  idx, k = k.divmod(block)
  prev = chars[idx]
  result << prev

  (n - 1).times do
    block >>= 1
    idx, k = k.divmod(block)
    prev =
      case prev
      when "a" then idx.zero? ? "b" : "c"
      when "b" then idx.zero? ? "a" : "c"
      else          idx.zero? ? "a" : "b"
      end
    result << prev
  end

  result
end