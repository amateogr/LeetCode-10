def maximum_xor(nums)
  mask = 0
  nums.each { |n| mask |= n }
  mask
end
