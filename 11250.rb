def is_good_array(nums)
  g = nums[0]
  i = 1
  n = nums.length
  while i < n
    g = g.gcd(nums[i])
    return true if g == 1
    i += 1
  end
  g == 1
end
