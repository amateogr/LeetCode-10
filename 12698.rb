def punishment_number(n)
  total = 0
  1.upto(n) do |i|
    sq = i * i
    total += sq if partitionable?(sq, i)
  end
  total
end

def partitionable?(num, target)
  return true if num == target
  return false if num < target || target.negative?

  pow = 10
  while pow <= num
    left, right = num.divmod(pow)
    return true if right <= target && partitionable?(left, target - right)

    pow *= 10
  end
  false
end