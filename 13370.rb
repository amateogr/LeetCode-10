def smallest_number(n)
  (1 << n.bit_length) - 1
end