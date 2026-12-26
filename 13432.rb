def count_partitions(nums)
  nums.sum.even? ? nums.length - 1 : 0
end