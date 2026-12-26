def decimal_representation(n)
  result = []
  power = 1

  while n > 0
    n, digit = n.divmod(10)
    result.unshift(digit * power) if digit > 0
    power *= 10
  end

  result
end