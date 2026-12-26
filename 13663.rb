def get_least_frequent_digit(n)
  freq = Array.new(10, 0)
  begin
    freq[n % 10] += 1
    n /= 10
  end while n > 0

  best_digit = 0
  best_freq = Float::INFINITY
  10.times do |d|
    c = freq[d]
    if c > 0 && c < best_freq
      best_freq = c
      best_digit = d
    end
  end
  best_digit
end