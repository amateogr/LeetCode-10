def max_distinct(s)
  mask = 0
  s.each_byte { |b| mask |= 1 << (b - 97) }
  count = 0
  while mask > 0
    mask &= mask - 1
    count += 1
  end
  count
end
