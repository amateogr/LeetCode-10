def minimum_operations(nums)
  ops = 0
  i = 0
  n = nums.length
  while i < n
    ops += 1 unless (nums[i] % 3).zero?
    i += 1
  end
  ops
end