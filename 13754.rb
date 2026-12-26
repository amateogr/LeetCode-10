def sum_and_multiply(n)
  x = 0
  sum = 0
  place = 1

  while n > 0
    digit = n % 10
    if digit != 0
      x += digit * place
      place *= 10
      sum += digit
    end
    n /= 10
  end

  x * sum
end