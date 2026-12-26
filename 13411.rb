def max_length(nums)
  n = nums.length
  best = 0
  0.upto(n - 1) do |i|
    p = 1
    g = 0
    l = 1
    i.upto(n - 1) do |j|
      x = nums[j]
      p *= x
      g = g.gcd(x)
      l = l.lcm(x)
      len = j - i + 1
      best = len if p == l * g && len > best
    end
  end
  best
end