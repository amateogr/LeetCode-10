def valid_digit(n, x)
  return false if n < 10

  found = false
  while n >= 10
    found = true if n % 10 == x
    n /= 10
  end

  found && n != x
end