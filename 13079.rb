def sum_of_encrypted_int(nums)
  total = 0
  nums.each do |n|
    max_digit = 0
    repunit = 0
    x = n
    while x > 0
      d = x % 10
      max_digit = d if d > max_digit
      repunit = repunit * 10 + 1
      x /= 10
    end
    total += max_digit * repunit
  end
  total
end