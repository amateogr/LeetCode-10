def mirror_distance(n)
  rev = 0
  x = n
  while x > 0
    rev = rev * 10 + x % 10
    x /= 10
  end
  (n - rev).abs
end