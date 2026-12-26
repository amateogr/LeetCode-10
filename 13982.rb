def max_digit_range(nums)
  max_range = -1
  total = 0

  nums.each do |n|
    x = n
    min_d = 9
    max_d = 0

    while x > 0
      d = x % 10
      min_d = d if d < min_d
      max_d = d if d > max_d
      x /= 10
    end

    range = max_d - min_d
    if range > max_range
      max_range = range
      total = n
    elsif range == max_range
      total += n
    end
  end

  total
end