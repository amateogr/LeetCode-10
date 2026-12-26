def minimum_one_bit_operations(n)
  ans = 0
  while n > 0
    ans ^= n
    n >>= 1
  end
  ans
end