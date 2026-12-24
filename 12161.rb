def pivot_array(nums, pivot)
  n = nums.length
  less = 0
  equal = 0
  i = 0
  while i < n
    x = nums[i]
    if x < pivot
      less += 1
    elsif x == pivot
      equal += 1
    end
    i += 1
  end

  res = Array.new(n)
  l = 0
  m = less
  r = less + equal
  i = 0
  while i < n
    x = nums[i]
    if x < pivot
      res[l] = x
      l += 1
    elsif x == pivot
      res[m] = x
      m += 1
    else
      res[r] = x
      r += 1
    end
    i += 1
  end

  res
end