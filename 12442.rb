def count_distinct_integers(nums)
  seen = {}
  nums.each do |n|
    seen[n] = true
    rev = 0
    x = n
    while x > 0
      rev = rev * 10 + x % 10
      x /= 10
    end
    seen[rev] = true
  end
  seen.size
end
