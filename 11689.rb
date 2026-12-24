def min_partitions(n)
  return 9 if n.include?('9')

  n.each_byte.max - 48
end