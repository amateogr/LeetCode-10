def get_sneaky_numbers(nums)
  n = nums.length - 2
  sum_diff = nums.sum - (n * (n - 1) / 2)
  sq_diff = nums.sum { |x| x * x } - ((n - 1) * n * (2 * n - 1) / 6)
  diff = Integer.sqrt(2 * sq_diff - sum_diff * sum_diff)
  [(sum_diff + diff) / 2, (sum_diff - diff) / 2]
end