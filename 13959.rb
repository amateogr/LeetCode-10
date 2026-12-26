def check_good_integer(n)
  diff = 0
  while n > 0
    d = n % 10
    diff += d * d - d
    n /= 10
  end
  diff >= 50
end