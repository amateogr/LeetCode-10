def max_pair_strength(nums)
  nums.sort!
  max_val = 0
  n = nums.length
  
  (n - 1).downto(0) do |i|
    (i - 1).downto(0) do |j|
      g = nums[i].gcd(nums[j])
      strength = (nums[i] * nums[j]) / (g * g)
      max_val = strength if strength > max_val
    end
    break if i > 0 && nums[i] * nums[i - 1] <= max_val
  end
  
  max_val
end