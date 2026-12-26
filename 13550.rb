def smallest_index(nums)
  nums.each_with_index do |num, i|
    sum = 0
    while num > 0
      sum += num % 10
      num /= 10
    end
    return i if sum == i
  end
  -1
end