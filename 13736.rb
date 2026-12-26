def min_moves(nums)
  max = nums[0]
  sum = 0
  i = 0
  n = nums.length

  while i < n
    x = nums[i]
    max = x if x > max
    sum += x
    i += 1
  end

  max * n - sum
end