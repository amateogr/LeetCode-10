def count_commas(n)
  total = 0
  threshold = 1_000
  while n >= threshold
    total += n - threshold + 1
    threshold *= 1_000
  end
  total
end