def min_operations(boxes)
  n = boxes.bytesize
  ans = Array.new(n, 0)

  count = 0
  ops = 0
  i = 0
  while i < n
    ans[i] += ops
    count += 1 if boxes.getbyte(i) == 49
    ops += count
    i += 1
  end

  count = 0
  ops = 0
  i = n - 1
  while i >= 0
    ans[i] += ops
    count += 1 if boxes.getbyte(i) == 49
    ops += count
    i -= 1
  end

  ans
end
