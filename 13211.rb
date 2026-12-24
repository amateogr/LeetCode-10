def valid_strings(n)
  limit = 1 << n
  mask_all = limit - 1
  result = []

  0.upto(mask_all) do |i|
    inv = mask_all ^ i
    next if (inv & (inv >> 1)) != 0

    result << i.to_s(2).rjust(n, '0')
  end

  result
end
