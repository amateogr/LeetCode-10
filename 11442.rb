def count_triplets(arr)
  prefix = 0
  ans = 0
  count = Hash.new(0)
  total = Hash.new(0)
  count[0] = 1

  arr.each_with_index do |val, k|
    prefix ^= val
    c = count[prefix]
    ans += c * k - total[prefix]
    count[prefix] = c + 1
    total[prefix] += k + 1
  end

  ans
end
