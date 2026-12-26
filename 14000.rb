def largest_integer(n, s)
  return 0 if s == 0
  return -1 if s > 9 * n

  q, r = s.divmod(9)
  res = 0
  q.times { res = res * 10 + 9 }
  if r > 0
    res = res * 10 + r
    (n - q - 1).times { res *= 10 }
  else
    (n - q).times { res *= 10 }
  end
  res
end