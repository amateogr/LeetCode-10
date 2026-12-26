def triangle_type(nums)
  a, b, c = nums
  return "none" if a + b <= c || a + c <= b || b + c <= a
  return "equilateral" if a == b && b == c
  return "isosceles" if a == b || b == c || a == c
  "scalene"
end