def digit_frequency_score(n)
  score = 0
  while n > 0
    score += n % 10
    n /= 10
  end
  score
end