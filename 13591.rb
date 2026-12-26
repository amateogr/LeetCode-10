def check_prime_frequency(nums)
  nums.tally.each_value do |c|
    next if c < 2
    return true if c == 2 || c == 3
    next if c.even? || c % 3 == 0

    i = 5
    prime = true
    while i * i <= c
      if c % i == 0 || c % (i + 2) == 0
        prime = false
        break
      end
      i += 6
    end
    return true if prime
  end

  false
end