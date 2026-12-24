def find_the_prefix_common_array(a, b)
  n = a.length
  seen = Array.new(n + 1, 0)
  common = 0
  result = Array.new(n)
  i = 0

  while i < n
    x = a[i]
    y = b[i]
    common += 1 if (seen[x] += 1) == 2
    common += 1 if (seen[y] += 1) == 2
    result[i] = common
    i += 1
  end

  result
end
