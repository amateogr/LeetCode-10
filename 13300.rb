def min_element(nums)
  min_sum = Float::INFINITY
  nums.each do |n|
    sum = 0
    while n > 0
      n, rem = n.divmod(10)
      sum += rem
    end
    min_sum = sum if sum < min_sum
  end
  min_sum
end