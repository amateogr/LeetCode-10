def max_containers(n, w, max_weight)
  total = n * n
  capacity = max_weight / w
  total < capacity ? total : capacity
end