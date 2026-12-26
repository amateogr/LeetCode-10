C5 = [
  [1],
  [1, 1],
  [1, 2, 1],
  [1, 3, 3, 1],
  [1, 4, 1, 4, 1]
].freeze

def triangular_sum(nums)
  m = nums.length - 1
  total = 0

  nums.each_with_index do |val, i|
    m2 = (m & i) == i ? 1 : 0
    a = m
    b = i
    m5 = 1
    while a > 0 || b > 0
      ai = a % 5
      bi = b % 5
      if bi > ai
        m5 = 0
        break
      end
      m5 = (m5 * C5[ai][bi]) % 5
      a /= 5
      b /= 5
    end
    coeff = (m5 * 6 + m2 * 5) % 10
    total = (total + val * coeff) % 10
  end

  total
end
