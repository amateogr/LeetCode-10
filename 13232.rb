def can_alice_win(nums)
  diff = 0
  nums.each { |n| n < 10 ? diff += n : diff -= n }
  diff != 0
end