def number_of_subarrays(nums, k)
  at_most(nums, k) - at_most(nums, k - 1)
end

def at_most(nums, k)
  return 0 if k < 0

  left = 0
  odd = 0
  count = 0

  nums.each_with_index do |num, right|
    odd += num & 1
    while odd > k
      odd -= nums[left] & 1
      left += 1
    end
    count += right - left + 1
  end

  count
end
