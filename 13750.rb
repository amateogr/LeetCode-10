def minimum_flips(n)
  len = n.bit_length
  half = len >> 1
  flips = 0
  i = 0
  while i < half
    flips += 2 if ((n >> i) & 1) != ((n >> (len - 1 - i)) & 1)
    i += 1
  end
  flips
end