def max_product(n)
  max1 = 0
  max2 = 0
  while n > 0
    d = n % 10
    if d >= max1
      max2 = max1
      max1 = d
    elsif d > max2
      max2 = d
    end
    n /= 10
  end
  max1 * max2
end