def count_digit_occurrences(nums, digit)
  count = 0
  nums.each do |n|
    while n > 0
      count += 1 if n % 10 == digit
      n /= 10
    end
  end
  count
end
