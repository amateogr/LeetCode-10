def total_waviness(num1, num2)
  count_waviness = lambda do |n|
    return 0 if n < 100

    digits = n.to_s.bytes.map { |b| b - 48 }
    length = digits.length
    memo = {}

    dfs = lambda do |pos, prev2, prev1, tight, started|
      return [1, 0] if pos == length

      key = (((((pos * 11 + (prev2 + 1)) * 11 + (prev1 + 1)) << 1) | tight) << 1) | started
      if tight == 0 && (cached = memo[key])
        return cached
      end

      limit = tight == 1 ? digits[pos] : 9
      total_cnt = 0
      total_sum = 0

      0.upto(limit) do |d|
        next_tight = (tight == 1 && d == limit) ? 1 : 0

        if started == 0 && d == 0
          cnt, sm = dfs.call(pos + 1, -1, -1, next_tight, 0)
          total_cnt += cnt
          total_sum += sm
        else
          wave = 0
          if started == 1 && prev2 >= 0
            if (prev1 > prev2 && prev1 > d) || (prev1 < prev2 && prev1 < d)
              wave = 1
            end
          end

          next_prev2 = started == 1 ? prev1 : -1
          cnt, sm = dfs.call(pos + 1, next_prev2, d, next_tight, 1)
          total_cnt += cnt
          total_sum += sm + cnt * wave
        end
      end

      res = [total_cnt, total_sum]
      memo[key] = res if tight == 0
      res
    end

    dfs.call(0, -1, -1, 1, 0)[1]
  end

  count_waviness.call(num2) - count_waviness.call(num1 - 1)
end
