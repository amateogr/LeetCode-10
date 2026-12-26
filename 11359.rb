def count_orders(n)
  mod = 1_000_000_007
  ans = 1
  2.upto(n) do |i|
    ans = ans * i % mod * (2 * i - 1) % mod
  end
  ans
end