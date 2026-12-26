def min_cutting_cost(n, m, k)
  cost = 0
  cost += k * (n - k) if n > k
  cost += k * (m - k) if m > k
  cost
end