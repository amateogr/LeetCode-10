def kth_character(k)
  n = k - 1
  shifts = 0
  while n > 0
    n &= n - 1
    shifts += 1
  end
  (97 + shifts % 26).chr
end