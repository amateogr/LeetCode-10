def sum_of_the_digits_of_harshad_number(x)
  sum = 0
  n = x
  while n > 0
    sum += n % 10
    n /= 10
  end
  (x % sum).zero? ? sum : -1
end