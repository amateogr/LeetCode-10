def generate_key(num1, num2, num3)
  key = 0
  place = 1
  4.times do
    d1 = num1 % 10
    d2 = num2 % 10
    d3 = num3 % 10
    min_d = d1 < d2 ? d1 : d2
    min_d = d3 if d3 < min_d
    key += min_d * place
    num1 /= 10
    num2 /= 10
    num3 /= 10
    place *= 10
  end
  key
end