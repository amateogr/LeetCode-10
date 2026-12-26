def path_in_zig_zag_tree(label)
  depth = label.bit_length
  res = Array.new(depth)
  idx = depth - 1
  lo = 1 << idx
  hi = (lo << 1) - 1

  while idx >= 0
    res[idx] = label
    label = (hi + lo - label) >> 1
    hi = lo - 1
    lo >>= 1
    idx -= 1
  end

  res
end
