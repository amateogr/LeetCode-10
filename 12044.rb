def count_max_or_subsets(nums)
  max_or = 0
  nums.each { |n| max_or |= n }
  size = nums.length

  dfs = lambda do |idx, cur|
    return 1 << (size - idx) if cur == max_or
    return 0 if idx == size

    dfs.call(idx + 1, cur | nums[idx]) + dfs.call(idx + 1, cur)
  end

  dfs.call(0, 0)
end
