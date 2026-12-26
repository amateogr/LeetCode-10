def get_final_state(nums, k, multiplier)
  return nums if multiplier == 1 || k == 0

  k.times do
    min_val = nums.min
    nums[nums.index(min_val)] = min_val * multiplier
  end

  nums
end