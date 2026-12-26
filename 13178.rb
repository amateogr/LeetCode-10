def number_of_child(n, k)
  cycle = (n - 1) * 2
  rem = k % cycle
  rem < n ? rem : cycle - rem
end